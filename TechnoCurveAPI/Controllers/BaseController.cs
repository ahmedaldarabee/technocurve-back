using AutoMapper;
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

        public BaseController(IUnitOfWork work,ILogger logger, IMapper mapper ){
            this.Work = work;
            this._logger = logger;
            this._mapper = mapper;
        }
    }
}
