using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Workflow.WorkflowStateControl;
using Petronas.Domain.Services.Workflow;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateControl;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.Workflow
{
    ///<Summary>
    /// 
    ///</Summary>
    public class WorkflowStateControlController : BaseController
    {
        private readonly IWorkflowStateControlService _workflowStateControlervice;
        ///<Summary>
        /// 
        ///</Summary>
        public WorkflowStateControlController(IWorkflowStateControlService service)
        {
            _workflowStateControlervice = service;
        }

        /// <summary>
        /// Create WorkflowStateControl
        /// </summary>
        /// <remarks></remarks>
        /// <param name="body">Create a  new WorkflowStateControl.</param>
        /// <response code="200">successful operation</response>
        [HttpPost]
        [Route("v1/workflowStateControl")]
        [SwaggerOperation("CreateWorkflowStateControl")]
        [SwaggerResponse(200, type: typeof(WorkflowStateControlViewModel))]
        public async Task<IHttpActionResult> CreateWorkflowStateControl([FromBody] CreateWorkflowStateControlViewModel body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var cmd = new CreateWorkflowStateControlCommand
            {
                WorkflowControlId = body.WorkflowControlId,
                WorkflowStateId = body.WorkflowStateId,
                AccessMode = body.AccessMode,
                Order = body.Order,
                CustomImplementation = body.CustomImplementation,
                WorkflowActorIds = body.WorkflowActorIds
            };

            var workflowStateControl = await _workflowStateControlervice.CreateAsync(cmd);

            return Ok(workflowStateControl);
        }

        /// <summary>
        /// Create Multiple WorkflowStateControl
        /// </summary>
        /// <remarks></remarks>
        /// <param name="cmd">Create a  new Multiple WorkflowStateControl.</param>
        /// <response code="200">successful operation</response>
        [HttpPost]
        [Route("v1/workflowStateControl/CreateMultipleWorkflowStateControl")]
        [SwaggerOperation("CreateMultipleWorkflowStateControl")]
        [SwaggerResponse(200, type: typeof(WorkflowStateControlViewModel))]
        public async Task<IHttpActionResult> CreateMultipleWorkflowStateControl([FromBody] CreateMultipleWorkflowStateControlCommand cmd)
        {
            var result = await _workflowStateControlervice.CreateMultipleAsync(cmd);

            return Ok(result);
        }


        /// <summary>
        /// Search WorkflowStateControl
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        /// <response code="404">No WorkflowStateControl found</response>
        [HttpPost]
        [Route("v1/workflowStateControl/filter")]
        [SwaggerOperation("SearchWorkflowStateControl")]
        [SwaggerResponse(200, type: typeof(WorkflowStateControlViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no WorkflowStateControl was not found")]
        public async Task<IHttpActionResult> SearchWorkflowStateControl(
            SearchWorkflowStateControlCommand filter
            )
        {

            var workflowStateControl = await _workflowStateControlervice.SearchAsync(filter);

            if (workflowStateControl == null)
            {
                return NotFound();
            }

            return Ok(workflowStateControl);
        }

        /// <summary>
        /// Get a WorkflowStateControl
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="id">The id of the WorkflowStateControl that needs to be retrieved</param>
        /// <response code="404">Cluster not found</response>
        [HttpGet]
        [Route("v1/workflowStateControl/{id}")]
        [SwaggerOperation("GetWorkflowStateControl")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the WorkflowStateControl was not found")]
        public async Task<IHttpActionResult> GetWorkflowStateControl(
            Guid id)
        {
            var cmd = new GetByIdCommand
            {
                Id = id
            };

            var workflowStateControl = await _workflowStateControlervice.GetAsync(cmd);

            if (workflowStateControl == null) return NotFound();

            return Ok(workflowStateControl);
        }

        /// <summary>
        /// Delete WorkflowStateControl
        /// </summary>
        /// <remarks>Delete WorkflowStateControl By Id</remarks>
        /// <param name="id">List of field ids that needs to be deleted</param>
        /// <response code="404">No field were found</response>
        [HttpDelete]
        [Route("v1/workflowStateControl/{id}")]
        [SwaggerOperation("DeleteWorkflowStateControl")]
        [SwaggerResponse(200, "Returns the number of Finding deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteWorkflowStateControl(Guid id)
        {
            var cmd = new DeleteByIdCommand
            {
                Id = id
            };

            var deleted = await _workflowStateControlervice.DeleteAsync(cmd);

            if (deleted == null)
            {
                return NotFound();
            }

            return Ok(deleted);
        }

        /// <summary>
        /// Update an WorkflowStateControl
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="body">Update an WorkflowStateControl</param>
        /// <response code="404">WorkflowStateControl not found</response>
        [HttpPut]
        [Route("v1/workflowStateControl")]
        [SwaggerOperation("UpdateWorkflowStateControl")]
        [SwaggerResponse(200, type: typeof(WorkflowStateControlViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the WorkflowStateControl was not found")]
        public async Task<IHttpActionResult> UpdateWorkflowStateControl([FromBody] UpdateWorkflowStateControlViewModel body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var cmd = new UpdateWorkflowStateControlCommand
            {
                Id = body.Id,
                //WorkflowControlId = body.WorkflowControlId,
                //WorkflowStateId = body.WorkflowStateId,
                AccessMode = body.AccessMode,
                Order = body.Order,
                CustomImplementation = body.CustomImplementation,
                WorkflowActorIds = body.WorkflowActorIds
            };

            var workflowStateControl = await _workflowStateControlervice.UpdateAsync(cmd);

            if (workflowStateControl == null)
            {
                return NotFound();
            }

            return Ok(workflowStateControl);
        }
    }
}