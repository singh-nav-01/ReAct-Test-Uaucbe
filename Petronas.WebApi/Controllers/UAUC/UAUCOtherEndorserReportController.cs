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
    public class UaucOtherEndorserReportController : BaseController
    {

        private readonly IUaucOtherEndorserReportService _uaucOtherEndorserReportService;
        ///<Summary>
        /// 
        ///</Summary>
        public UaucOtherEndorserReportController(IUaucOtherEndorserReportService service)
        {
            _uaucOtherEndorserReportService = service;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/uaucOtherEndorser")]
        [SwaggerOperation("CreateUAUCOtherEndorserReport")]
        [SwaggerResponse(200, type: typeof(UaucReportViewModel))]
        public async Task<IHttpActionResult> CreateUAUCOtherEndorserReport([FromBody] CreateUAUCOtherEndorserReportCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var uaucOtherEndorserReport = await _uaucOtherEndorserReportService.CreateAsync(body);

            return Ok(uaucOtherEndorserReport);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/uaucOtherEndorser/filter")]
        [SwaggerOperation("SearchUAUCOtherEndorserReport")]
        [SwaggerResponse(200, type: typeof(UaucReportViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no UAUCOtherEndorserReport was not found")]
        public async Task<IHttpActionResult> SearchUAUCOtherEndorserReport([FromBody] SearchUAUCOtherEndorserReportCommand filter)
        {

            var uaucOtherEndorserReports = await _uaucOtherEndorserReportService.SearchAsync(filter);

            if (uaucOtherEndorserReports == null)
            {
                return NotFound();
            }

            return Ok(uaucOtherEndorserReports);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpDelete]
        [Route("v1/uaucOtherEndorser/{id}")]
        [SwaggerOperation("DeleteUAUCOtherEndorserReport")]
        [SwaggerResponse(200, "Returns the number of UAUCOTherEndorserReport deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteUAUCOtherEndorserReport(Guid id)
        {
            var cmd = new DeleteUAUCOtherEndorserReportByIdCommand
            {
                Id = id
            };

            var deleted = await _uaucOtherEndorserReportService.DeleteAsync(cmd);

            return Ok(deleted);
        }
    }
}
