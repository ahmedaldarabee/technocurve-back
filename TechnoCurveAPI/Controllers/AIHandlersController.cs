using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TechnoCurveCore.DTOs;
using TechnoCurveCore.Interfaces;

namespace TechnoCurveAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AIHandlersController : ControllerBase
    {
        private readonly IAIHandler _aiService;

        public AIHandlersController(IAIHandler aiService)
        {
            _aiService = aiService;
        }

        [HttpPost("Ask")]
        public async Task<IActionResult> AIQuestion([FromBody] AskRequest request){

            if (string.IsNullOrWhiteSpace(request.userQuery))
                return BadRequest("Oops, you must send corrected query");

            var result = await this._aiService.UserQueryHandlingAsync(request.userQuery);

            if(result == null)
                return BadRequest("Oops, something went wrong about handle your question");

            return Ok(result);
        }
    }
}
