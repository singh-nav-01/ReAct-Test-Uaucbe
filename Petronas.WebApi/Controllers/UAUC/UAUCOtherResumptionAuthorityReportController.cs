using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Services.UAUC;
using Petronas.Domain.ViewModel.UAUC;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers
{
    ///<Summary>
    /// 
    ///</Summary>
    public class UaucOtherResumptionAuthorityReportController : BaseController
    {

        private readonly IUaucOtherResumptionAuthorityReportService _uaucReportOtherResumptionAuthorityService;
        ///<Summary>
        /// 
        ///</Summary>
        public UaucOtherResumptionAuthorityReportController(IUaucOtherResumptionAuthorityReportService service)
        {
            _uaucReportOtherResumptionAuthorityService = service;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/uaucOtherResumptionAuthority")]
        [SwaggerOperation("CreateUAUCReportOtherResumptionAuthority")]
        [SwaggerResponse(200, type: typeof(UaucReportViewModel))]
        public async Task<IHttpActionResult> CreateUAUCReportOtherResumptionAuthority([FromBody] CreateUAUCReportOtherResumptionAuthorityCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var uaucReportOtherResumptionAuthority = await _uaucReportOtherResumptionAuthorityService.CreateAsync(body);

            return Ok(uaucReportOtherResumptionAuthority);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/uaucOtherResumptionAuthority/filter")]
        [SwaggerOperation("SearchUAUCReportOtherResumptionAuthority")]
        [SwaggerResponse(200, type: typeof(UaucReportViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no UAUCReportOtherResumptionAuthority was not found")]
        public async Task<IHttpActionResult> SearchUAUCReportOtherResumptionAuthority([FromBody] SearchUAUCReportOtherResumptionAuthorityCommand filter)
        {

            var uaucReportOtherResumptionAuthorities = await _uaucReportOtherResumptionAuthorityService.SearchAsync(filter);

            if (uaucReportOtherResumptionAuthorities == null)
            {
                return NotFound();
            }

            return Ok(uaucReportOtherResumptionAuthorities);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpDelete]
        [Route("v1/uaucOtherResumptionAuthority/{id}")]
        [SwaggerOperation("DeleteUAUCReportOtherResumptionAuthority")]
        [SwaggerResponse(200, "Returns the number of UAUCReportOTherResumptionAuthority deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteUAUCReportOtherResumptionAuthority(Guid id)
        {
            var cmd = new DeleteUAUCReportOtherResumptionAuthorityByIdCommand
            {
                Id = id
            };

            var deleted = await _uaucReportOtherResumptionAuthorityService.DeleteAsync(cmd);

            return Ok(deleted);
        }
    }
}
