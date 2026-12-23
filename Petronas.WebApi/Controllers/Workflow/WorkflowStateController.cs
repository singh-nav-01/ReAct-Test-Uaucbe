using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Workflow.WorkflowState;
using Petronas.Domain.Services.Workflow;
using Petronas.Domain.ViewModel.Workflow.WorkflowState;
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
    public class WorkflowStateController : BaseController
    {
        private readonly IWorkflowStateService _workflowStateService;
        ///<Summary>
        /// 
        ///</Summary>
        public WorkflowStateController(IWorkflowStateService service)
        {
            _workflowStateService = service;
        }

        /// <summary>
        /// Create WorkflowState
        /// </summary>
        /// <remarks></remarks>
        /// <param name="body">Create a  new WorkflowState.</param>
        /// <response code="200">successful operation</response>
        [HttpPost]
        [Route("v1/workflowState")]
        [SwaggerOperation("CreateWorkflowState")]
        [SwaggerResponse(200, type: typeof(WorkflowStateViewModel))]
        public async Task<IHttpActionResult> CreateWorkflowState([FromBody] CreateWorkflowStateViewModel body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var cmd = new CreateWorkflowStateCommand
            {
                Id = body.Id,
                InternalName = body.InternalName,
                DisplayName = body.DisplayName,
                Order = body.Order,
                IsBegin = body.IsBegin,
                CustomImplementation = body.CustomImplementation,
                WorkflowConfigurationId = body.WorkflowConfigurationId,
                DefaultMode = body.DefaultMode
            };

            var workflowState = await _workflowStateService.CreateAsync(cmd);

            return Ok(workflowState);
        }


        /// <summary>
        /// Search WorkflowState
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        /// <response code="404">No WorkflowState found</response>
        [HttpPost]
        [Route("v1/workflowState/filter")]
        [SwaggerOperation("SearchWorkflowState")]
        [SwaggerResponse(200, type: typeof(WorkflowStateViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no WorkflowState was not found")]
        public async Task<IHttpActionResult> SearchWorkflowState(
            SearchWorkflowStateCommand filter
            )
        {

            var workflowState = await _workflowStateService.SearchAsync(filter);

            if (workflowState == null)
            {
                return NotFound();
            }

            return Ok(workflowState);
        }

        /// <summary>
        /// Search All WorkflowState
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        /// <response code="404">No WorkflowState found</response>
        [HttpGet]
        [Route("v1/workflowState/SearchAllWorkflowState")]
        [SwaggerOperation("SearchAllWorkflowState")]
        [SwaggerResponse(200, type: typeof(WorkflowStateViewModel))]
        public async Task<IHttpActionResult> SearchAllWorkflowState(
            [FromUri] Guid workflowConfigurationId)
        {
            var cmd = new SearchAllWorkflowStateCommand
            {
                WorkflowConfigurationId = workflowConfigurationId
            };

            var roles = await _workflowStateService.SearchAllWorkflowState(cmd);

            if (roles == null)
            {
                return NotFound();
            }

            return Ok(roles);
        }

        /// <summary>
        /// Get a WorkflowState
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="id">The id of the WorkflowState that needs to be retrieved</param>
        /// <response code="404">Cluster not found</response>
        [HttpGet]
        [Route("v1/workflowState/{id}")]
        [SwaggerOperation("GetWorkflowState")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the WorkflowState was not found")]
        public async Task<IHttpActionResult> GetWorkflowState(
            Guid id)
        {
            var cmd = new GetByIdCommand
            {
                Id = id
            };

            var workflowState = await _workflowStateService.GetAsync(cmd);

            if (workflowState == null) return NotFound();

            return Ok(workflowState);
        }

        /// <summary>
        /// Delete WorkflowState
        /// </summary>
        /// <remarks>Delete WorkflowState By Id</remarks>
        /// <param name="id">List of field ids that needs to be deleted</param>
        /// <response code="404">No field were found</response>
        [HttpDelete]
        [Route("v1/workflowState/{id}")]
        [SwaggerOperation("DeleteWorkflowState")]
        [SwaggerResponse(200, "Returns the number of Finding deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteWorkflowState(Guid id)
        {
            var cmd = new DeleteByIdCommand
            {
                Id = id
            };

            var deleted = await _workflowStateService.DeleteAsync(cmd);

            if (deleted == null)
            {
                return NotFound();
            }

            return Ok(deleted);
        }

        /// <summary>
        /// Update an WorkflowState
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="body">Update an WorkflowState</param>
        /// <response code="404">WorkflowState not found</response>
        [HttpPut]
        [Route("v1/workflowState")]
        [SwaggerOperation("UpdateWorkflowState")]
        [SwaggerResponse(200, type: typeof(WorkflowStateViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the WorkflowState was not found")]
        public async Task<IHttpActionResult> UpdateWorkflowState([FromBody] UpdateWorkflowStateViewModel body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var cmd = new UpdateWorkflowStateCommand
            {
                Id = body.Id,
                InternalName = body.InternalName,
                DisplayName = body.DisplayName,
                Order = body.Order,
                IsBegin = body.IsBegin,
                CustomImplementation = body.CustomImplementation,
                WorkflowConfigurationId = body.WorkflowConfigurationId,
                DefaultMode = body.DefaultMode
            };

            var workflowState = await _workflowStateService.UpdateAsync(cmd);

            if (workflowState == null)
            {
                return NotFound();
            }

            return Ok(workflowState);
        }
    }
}