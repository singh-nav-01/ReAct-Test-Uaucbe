using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Workflow.WorkflowStateTask;
using Petronas.Domain.Services.Workflow;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateTask;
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
    public class WorkflowStateTaskController : BaseController
    {
        private readonly IWorkflowStateTaskService _workflowStateTaskervice;
        ///<Summary>
        /// 
        ///</Summary>
        public WorkflowStateTaskController(IWorkflowStateTaskService service)
        {
            _workflowStateTaskervice = service;
        }

        /// <summary>
        /// Create WorkflowStateTask
        /// </summary>
        /// <remarks></remarks>
        /// <param name="body">Create a  new WorkflowStateTask.</param>
        /// <response code="200">successful operation</response>
        [HttpPost]
        [Route("v1/workflowStateTask")]
        [SwaggerOperation("CreateWorkflowStateTask")]
        [SwaggerResponse(200, type: typeof(WorkflowStateTaskViewModel))]
        public async Task<IHttpActionResult> CreateWorkflowStateTask([FromBody] CreateWorkflowStateTaskViewModel body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var cmd = new CreateWorkflowStateTaskCommand
            {
                WorkflowStateId = body.WorkflowStateId,
                Name = body.Name,
                Description = body.Description,
                UrlForDetail = body.UrlForDetail,
                RequiredAction = body.RequiredAction,
                CustomImplementation = body.CustomImplementation,
                WorkflowActorIds = body.WorkflowActorIds
            };

            var workflowStateTask = await _workflowStateTaskervice.CreateAsync(cmd);

            return Ok(workflowStateTask);
        }


        /// <summary>
        /// Search WorkflowStateTask
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        /// <response code="404">No WorkflowStateTask found</response>
        [HttpPost]
        [Route("v1/workflowStateTask/filter")]
        [SwaggerOperation("SearchWorkflowStateTask")]
        [SwaggerResponse(200, type: typeof(WorkflowStateTaskViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no WorkflowStateTask was not found")]
        public async Task<IHttpActionResult> SearchWorkflowStateTask(
            SearchWorkflowStateTaskCommand filter
            )
        {

            var workflowStateTask = await _workflowStateTaskervice.SearchAsync(filter);

            if (workflowStateTask == null)
            {
                return NotFound();
            }

            return Ok(workflowStateTask);
        }

        /// <summary>
        /// Get a WorkflowStateTask
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="id">The id of the WorkflowStateTask that needs to be retrieved</param>
        /// <response code="404">Cluster not found</response>
        [HttpGet]
        [Route("v1/workflowStateTask/{id}")]
        [SwaggerOperation("GetWorkflowStateTask")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the WorkflowStateTask was not found")]
        public async Task<IHttpActionResult> GetWorkflowStateTask(
            Guid id)
        {
            var cmd = new GetByIdCommand
            {
                Id = id
            };

            var workflowStateTask = await _workflowStateTaskervice.GetAsync(cmd);

            if (workflowStateTask == null) return NotFound();

            return Ok(workflowStateTask);
        }

        /// <summary>
        /// Delete WorkflowStateTask
        /// </summary>
        /// <remarks>Delete WorkflowStateTask By Id</remarks>
        /// <param name="id">List of field ids that needs to be deleted</param>
        /// <response code="404">No field were found</response>
        [HttpDelete]
        [Route("v1/workflowStateTask/{id}")]
        [SwaggerOperation("DeleteWorkflowStateTask")]
        [SwaggerResponse(200, "Returns the number of Finding deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteWorkflowStateTask(Guid id)
        {
            var cmd = new DeleteByIdCommand
            {
                Id = id
            };

            var deleted = await _workflowStateTaskervice.DeleteAsync(cmd);

            if (deleted == null)
            {
                return NotFound();
            }

            return Ok(deleted);
        }

        /// <summary>
        /// Update an WorkflowStateTask
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="body">Update an WorkflowStateTask</param>
        /// <response code="404">WorkflowStateTask not found</response>
        [HttpPut]
        [Route("v1/workflowStateTask")]
        [SwaggerOperation("UpdateWorkflowStateTask")]
        [SwaggerResponse(200, type: typeof(WorkflowStateTaskViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the WorkflowStateTask was not found")]
        public async Task<IHttpActionResult> UpdateWorkflowStateTask([FromBody] UpdateWorkflowStateTaskViewModel body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var cmd = new UpdateWorkflowStateTaskCommand
            {
                Id = body.Id,
                WorkflowStateId = body.WorkflowStateId,
                Name = body.Name,
                Description = body.Description,
                UrlForDetail = body.UrlForDetail,
                RequiredAction = body.RequiredAction,
                CustomImplementation = body.CustomImplementation,
                WorkflowActorIds = body.WorkflowActorIds
            };

            var workflowStateTask = await _workflowStateTaskervice.UpdateAsync(cmd);

            if (workflowStateTask == null)
            {
                return NotFound();
            }

            return Ok(workflowStateTask);
        }
    }
}