
using Microsoft.Extensions.Configuration;
using Mscc.GenerativeAI;
using Mscc.GenerativeAI.Types;
using TechnoCurveCore.Interfaces;
using TechnoCurveCore.Services;

namespace TechnoCurveInfrastructure.Repositories.Services
{
    public class AIHandler : IAIHandler {

        private readonly IConfiguration _config;
        private readonly IStoreService _storeService;

        public AIHandler(IConfiguration config, IStoreService storeService){
            _config = config;
            _storeService = storeService;
        }

        public async Task<string> UserQueryHandlingAsync(string userQuery){
            var apiKey = this._config["Gemini:APIKey"];

            if (string.IsNullOrWhiteSpace(apiKey)) 
                return null;

            var googleAI = new GoogleAI(apiKey: apiKey);

            if (googleAI == null) 
                return null;

            var tools = new Tools {
                new Tool {
                    FunctionDeclarations = new List<FunctionDeclaration>{
                        new FunctionDeclaration
                        {
                            Name = "GetStoreFAQInfoAsync",
                            Description = "answer questions about our products that stored in database",
                            Parameters = new Schema{
                                Type= ParameterType.Object,
                                Properties = new Dictionary<string,Schema>{
                                    ["userQuery"] = new Schema{
                                        Type = ParameterType.String,
                                        Description = "query about any product"
                                    }
                                },
                                Required = new List<string>{ "userQuery" }
                            }
                        }
                    }
                }
            };

            if (tools == null) 
                return null;

            string path = Path.Combine(AppContext.BaseDirectory, "Data", "Prompt", "Prompt.txt");
            
            if (!File.Exists(path))
                throw new FileNotFoundException($"Prompt file not found at: {path}");
            
            string prompt = await File.ReadAllTextAsync(path);
            Content systemInstructions = new Content(prompt);

            var model = googleAI.GenerativeModel(
                model: Model.Gemini3Flash,
                systemInstruction: systemInstructions,
                tools:tools
            );

            if (model == null) 
                return null;

            GenerateContentResponse response = await model.GenerateContent(userQuery);

            var functionCall = response.FunctionCalls?.FirstOrDefault();

            if (functionCall != null)
            {
                var resultTxt = string.Empty;

                if (functionCall.Name == "GetStoreFAQInfoAsync"){
                    resultTxt = await this._storeService.GetStoreFAQInfoAsync(userQuery);
                }

                var userContent = new Content(userQuery, Role.User);

                var modelContent = new Content{
                    Role = Role.Model,

                    Parts = response.Candidates?[0]?.Content?.Parts?.Cast<IPart>().ToList() ?? new List<IPart> { new Part { FunctionCall = functionCall } }
                };


                var functionResponse = new Content
                {

                    Role = Role.Function,
                    Parts = new List<IPart> {
                    new Part
                    {
                        FunctionResponse = new FunctionResponse
                        {
                            Name = functionCall.Name,
                            Response = new {result = resultTxt}
                        }
                    }
                }
                };

                var request = new GenerateContentRequest
                {
                    Contents = new List<Content>
                {
                    userContent,
                    modelContent,
                    functionResponse
                }
                };

                var finalResponse = await model.GenerateContent(request);

                return finalResponse.Text ?? "request success";
            }
            return response.Text ?? "Oops, can not be answer about your question...";
        }
    }
}
