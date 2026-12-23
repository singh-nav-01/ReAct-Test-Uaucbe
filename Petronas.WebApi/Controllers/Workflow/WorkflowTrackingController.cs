using Petronas.Domain.Commands.Workflow.WorkflowTracking;
using Petronas.Domain.Services.Workflow;
using Petronas.Workflow.Model;
using Swashbuckle.Swagger.Annotations;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.Workflow
{
    ///<Summary>
    /// 
    ///</Summary>
    public class WorkflowTrackingController : BaseController
    {
        private readonly IWorkflowTrackingService _wfTrackingService;
        ///<Summary>
        /// 
        ///</Summary>
        public WorkflowTrackingController(IWorkflowTrackingService service)
        {
            _wfTrackingService = service;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/workflowTrackings/filter")]
        [SwaggerOperation("GetWorkflowTrackings")]
        [SwaggerResponse(200, type: typeof(WorkflowTrackingViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no WorkflowTrackings was not found")]
        public async Task<IHttpActionResult> GetWorkflowTrackings([FromBody] GetWorkflowTrackingsCommand filter)
        {
            if (filter == null)
            {
                filter = new GetWorkflowTrackingsCommand();
            }

            var wfTrackings = await _wfTrackingService.GetAsync(filter);

            if (wfTrackings == null)
            {
                return NotFound();
            }

            return Ok(wfTrackings);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/workflowTrackings/multipleWorkflowTracking/filter")]
        [SwaggerOperation("GetWorkflowTrackings")]
        [SwaggerResponse(200, type: typeof(WorkflowTrackingViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no WorkflowTrackings was not found")]
        public async Task<IHttpActionResult> GetMultipleWorkflowTrackings([FromBody] GetMultipleWorkflowTrackingsCommand filter)
        {
            if (filter == null) filter = new GetMultipleWorkflowTrackingsCommand();

            var wfTrackings = await _wfTrackingService.GetMultipleAsync(filter);

            if (wfTrackings == null)
            {
                return NotFound();
            }

            return Ok(wfTrackings);
        }
    }
}