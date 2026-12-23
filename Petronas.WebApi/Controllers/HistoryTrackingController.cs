using Petronas.Domain.Commands.HistoryTracking;
using Petronas.Domain.Services;
using Petronas.Domain.ViewModel.HistoryTracking;
using Swashbuckle.Swagger.Annotations;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers
{
    ///<Summary>
    /// 
    ///</Summary>
    public class HistoryTrackingController : BaseController
    {
        private readonly IHistoryTrackingService _service;
        ///<Summary>
        /// 
        ///</Summary>
        public HistoryTrackingController(IHistoryTrackingService service)
        {
            _service = service;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/historyTrackings/filter")]
        [SwaggerOperation("GetHistoryTrackings")]
        [SwaggerResponse(200, type: typeof(HistoryTrackingViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If HistoryTracking was not found")]
        public virtual Task<IHttpActionResult> GetHistoryTrackings([FromBody] GetHistoryTrackingsCommand filter)
        {
            var command = new GetMultipleHistoryTrackingsCommand
            {
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                OrderBy = filter.OrderBy,
                OrderDirection = filter.OrderDirection,

                ListModels = new List<Domain.ViewModel.WorkflowHistoryTrackingModel>
                {
                    filter.Model
                }
            };

            return GetMultipleHistoryTrackings(command);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/historyTrackings/multipleHistoryTracking/filter")]
        [SwaggerOperation("GetHistoryTrackings")]
        [SwaggerResponse(200, type: typeof(HistoryTrackingViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If HistoryTracking was not found")]
        public async Task<IHttpActionResult> GetMultipleHistoryTrackings([FromBody] GetMultipleHistoryTrackingsCommand filter)
        {
            if (filter == null) filter = new GetMultipleHistoryTrackingsCommand();

            var result = await _service.GetAsync(filter);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }
    }
}