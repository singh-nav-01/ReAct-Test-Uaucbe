using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Domain.Commands.ExternalService;
using Petronas.Domain.Handlers.ExternalService;
using Petronas.Domain.Services.ExternalService;
using Petronas.WebApi.Filters;
using Swashbuckle.Swagger.Annotations;
using System.Configuration;
using System.Threading.Tasks;
using System.Web.Http;
using WebApi.OutputCache.V2;

namespace Petronas.WebApi.Controllers.ExternalService
{
    ///<Summary>
    /// 
    ///</Summary>
    public class ExternalServiceController : BaseController
    {
        private readonly IExternalService _service;

        ///<Summary>
        /// 
        ///</Summary>
        public ExternalServiceController(IExternalService service)
        {
            _service = service;
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("v1/ExternalService/MarsKpi")]
        [SwaggerOperation("MarsKpi")]
        [AllowAnonymous]
        [ApiKeyAuthorize]
        public async Task<IHttpActionResult> MarsKpi([FromUri] MarsKpiCommand command)
        {
            var result = await _service.MarsKpiAsync(command);
            return Ok(result.Kpis);
        }

        [HttpGet]
        [Route("v1/ExternalService/UhseMarsKpi")]
        [SwaggerOperation("MarsKpi")]
        [AllowAnonymous]
        [ApiKeyAuthorize]
        public async Task<IHttpActionResult> UhseMarsKpi()
        {
            var queryParams = Request.RequestUri.Query;

            var uhseUrl = $"{ConfigurationManager.AppSettings[Constant.Configuration.HseRootUrl]}/api/MarsIntegrationApi/Incident{queryParams}";
            var res = ApiHelper.Get(uhseUrl);
            if (!res.IsSuccessStatusCode)
            {
                return Content(res.StatusCode, await res.Content.ReadAsStringAsync());
            }
            return ResponseMessage(res);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("v1/ExternalService/Abr/Potential-zeto-violation")]
        [SwaggerOperation("ABR Get Potential Zeto Violation")]
        [CacheOutput(ClientTimeSpan = 120, ServerTimeSpan = 120)]
        [AllowAnonymous]
        [ApiKeyAuthorize]
        public async Task<IHttpActionResult> AbrPotentialZetoViolation([FromUri] AbrPotentialZetoViolationCommand command)
        {
            var result = await _service.AbrPotentialZetoViolationAsync(command != null ? command : new AbrPotentialZetoViolationCommand());
            return Ok(result);
        }

        [HttpGet]
        [Route("v1/external-service/aiira/data")]
        [SwaggerOperation("AIIRA get data")]
        [AllowAnonymous]
        [ApiKeyAuthorize]
        public async Task<IHttpActionResult> AIIRAData([FromUri] AIIRADataCommand query)
        {
            var result = await _service.AIIRADataAsync(query);
            return Ok(result);
        }

        [HttpGet]
        [Route("v1/external-service/action-item")]
        [SwaggerOperation("Get Action Items")]
        [AllowAnonymous]
        [ApiKeyAuthorize]
        public async Task<IHttpActionResult> GetActionItems()
        {
            var result = await _service.GetActionItems(new ExternalActionItemCommand());
            return Ok(result);
        }
    }
}
