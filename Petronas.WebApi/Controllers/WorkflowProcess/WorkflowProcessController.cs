using Petronas.Domain.Commands.WorkflowProcess;
using Petronas.Domain.Services.WorkflowProcess;
using Petronas.Workflow.Model;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.WorkflowProcess
{
    ///<Summary>
    /// 
    ///</Summary>
    public class WorkflowProcessController : BaseController
    {
        private readonly IWorkflowProcessService _wfProcessService;
        ///<Summary>
        /// 
        ///</Summary>
        public WorkflowProcessController(IWorkflowProcessService service)
        {
            _wfProcessService = service;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("v1/workflowProcess/getAimWorkflowProcess/{id}")]
        [SwaggerOperation("getAimWorkflowProcess")]
        [SwaggerResponse(200, type: typeof(WorkflowTrackingViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no getAimWorkflowProcess was not found")]
        public async Task<IHttpActionResult> GetAimWorkflowProcess(Guid id)
        {
            var cmd = new GetAimWorkflowProcessCommand { RecordId = id };

            var wfTrackings = await _wfProcessService.GetAimWorkflowProcess(cmd);

            if (wfTrackings == null)
            {
                return NotFound();
            }

            return Ok(wfTrackings);
        }
    }
}