using AutoMapper;
using Ganss.Xss;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TechnoCurveCore.Interfaces;

namespace TechnoCurveAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController : ControllerBase {
        protected readonly IUnitOfWork Work;
        protected readonly ILogger _logger;
        protected readonly IMapper _mapper;
        protected readonly IHtmlSanitizer _sanitizer;

        public BaseController(IUnitOfWork work,ILogger logger, IMapper mapper, IHtmlSanitizer sanitizer){
            this.Work = work;
            this._logger = logger;
            this._mapper = mapper;
            this._sanitizer = sanitizer;
        }
    }
}
