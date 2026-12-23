using Petronas.Domain.Commands;
using Petronas.Domain.Services;
using Swashbuckle.Swagger.Annotations;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers
{
    ///<Summary>
    /// 
    ///</Summary>
    [RoutePrefix("v1/InsightIncident")]
    public class InsightIncidentController : BaseController
    {
        private readonly IIncidentService _incidentService;

        ///<Summary>
        /// 
        ///</Summary>
        public InsightIncidentController(IIncidentService incidentService)
        {
            _incidentService = incidentService;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("syncUhseIncident")]
        [SwaggerOperation("syncUhseIncident")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no Item was not found")]
        public async Task<IHttpActionResult> SyncIncidentAsync([FromBody] SyncUhseIncidentCommand request)
        {
            if (request == null)
                request = new SyncUhseIncidentCommand();

            var result = await _incidentService.SyncUhseIncident(request);

            return Ok(result);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("syncEdhIncident")]
        [SwaggerOperation("syncEdhIncident")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no Item was not found")]
        public async Task<IHttpActionResult> SyncIncidentAsync([FromBody] SyncEdhIncidentCommand request)
        {
            if (request == null)
                request = new SyncEdhIncidentCommand();

            var result = await _incidentService.SyncEdhIncident(request);

            return Ok(result);
        }
    }
}
