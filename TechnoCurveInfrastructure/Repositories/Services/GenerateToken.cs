using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TechnoCurveCore.Entities;
using TechnoCurveCore.Services;

namespace TechnoCurveInfrastructure.Repositories.Services {
    public class GenerateToken : IGenerateToken {

        private readonly IConfiguration _config;
        private readonly ILogger<GenerateToken> _logger;

        public GenerateToken(IConfiguration config, ILogger<GenerateToken> logger)
        {
            _config = config;
            _logger = logger;
        }

        public string GetAndCreateToken(AppUser user){
            try {

                var IssuerConfigKey = this._config["Token:Issuer"];
                var SecretConfigKey = this._config["Token:SecretKey"];
                var AudienceConfig  = this._config["Token:Audience"];


                var claimsPayload = new[] {
                    new Claim(ClaimTypes.Name,user.UserName!),
                    new Claim(ClaimTypes.Email,user.Email!),
                };

                //this part to to create security token and to validate token when the server received it to check if changed or not !
                var encodedSecretKey = Encoding.UTF8.GetBytes(SecretConfigKey!);
                var securedSecret = new SymmetricSecurityKey(encodedSecretKey);
                var JWTHeader = new SigningCredentials(securedSecret,SecurityAlgorithms.HmacSha256);
                
                //Payload be as: issuer + audience + expires + claims
                var token = new JwtSecurityToken(
                    issuer: IssuerConfigKey,
                    audience: AudienceConfig,
                    expires: DateTime.UtcNow.AddMinutes(10),
                    claims: claimsPayload,
                    signingCredentials: JWTHeader
                 );

                string accessToken = new JwtSecurityTokenHandler().WriteToken(token);
                return accessToken;
            }
            catch (Exception ex){
                this._logger.LogError($"Refresh Token Creating Error {ex.Message}");
                throw new Exception(ex.Message);
            }
        }
    }
}
