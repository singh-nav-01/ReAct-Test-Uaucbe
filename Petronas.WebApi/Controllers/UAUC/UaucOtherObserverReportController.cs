using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Services.UAUC;
using Petronas.Domain.ViewModel.UAUC;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.UAUC
{
    ///<Summary>
    /// 
    ///</Summary>
    public class UaucOtherObserverReportController : BaseController
    {
        private readonly IUaucOtherObserverReportService _uaucOtherObserverReportService;
        ///<Summary>
        /// 
        ///</Summary>
        public UaucOtherObserverReportController(IUaucOtherObserverReportService service)
        {
            _uaucOtherObserverReportService = service;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/uaucOtherObserver")]
        [SwaggerOperation("CreateUaucOtherObserver")]
        public async Task<IHttpActionResult> CreateUaucOtherObserver([FromBody] CreateOtherObserverReportCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var _uaucOtherObserver = await _uaucOtherObserverReportService.CreateAsync(body);

            return Ok(_uaucOtherObserver);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/uaucOtherObserver/filter")]
        [SwaggerOperation("SearchUaucOtherObserver")]
        [SwaggerResponse(200, type: typeof(UaucOtherObserverViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no Other Observer was not found")]
        public async Task<IHttpActionResult> SearchUaucOtherObserver([FromBody] SearchOtherObserverCommand filter)
        {

            var uaucOtherObserver = await _uaucOtherObserverReportService.SearchAsync(filter);

            if (uaucOtherObserver == null)
            {
                return NotFound();
            }

            return Ok(uaucOtherObserver);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpDelete]
        [Route("v1/uaucOtherObserver/{id}")]
        [SwaggerOperation("DeleteUaucOtherObserver")]
        [SwaggerResponse(200, "Returns the number of Other Observer deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteUaucOtherObserver(Guid id)
        {
            var cmd = new DeleteOtherObserverCommand()
            {
                Id = id
            };

            var deleted = await _uaucOtherObserverReportService.DeleteAsync(cmd);

            return Ok(deleted);
        }
    }
}