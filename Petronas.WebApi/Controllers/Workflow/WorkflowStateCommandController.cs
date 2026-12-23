using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Workflow.WorkflowStateCommand;
using Petronas.Domain.Services.Workflow;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateCommand;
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
    public class WorkflowStateCommandController : BaseController
    {
        private readonly IWorkflowStateCommandService _workflowStateCommandService;
        ///<Summary>
        /// 
        ///</Summary>
        public WorkflowStateCommandController(IWorkflowStateCommandService service)
        {
            _workflowStateCommandService = service;
        }

        /// <summary>
        /// Create WorkflowStateCommand
        /// </summary>
        /// <remarks></remarks>
        /// <param name="cmd">Create a  new WorkflowStateCommand.</param>
        /// <response code="200">successful operation</response>
        [HttpPost]
        [Route("v1/workflowStateCommand")]
        [SwaggerOperation("CreateWorkflowStateCommand")]
        [SwaggerResponse(200, type: typeof(WorkflowStateCommandViewModel))]
        public async Task<IHttpActionResult> CreateWorkflowStateCommand([FromBody] CreateWorkflowStateCommandCommand cmd)
        {
            if (cmd == null)
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            var workflowStateCommand = await _workflowStateCommandService.CreateAsync(cmd);

            return Ok(workflowStateCommand);
        }


        /// <summary>
        /// Search WorkflowStateCommand
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        /// <response code="404">No WorkflowStateCommand found</response>
        [HttpPost]
        [Route("v1/workflowStateCommand/filter")]
        [SwaggerOperation("SearchWorkflowStateCommand")]
        [SwaggerResponse(200, type: typeof(WorkflowStateCommandViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no WorkflowStateCommand was not found")]
        public async Task<IHttpActionResult> SearchWorkflowStateCommand(
            SearchWorkflowStateCommandCommand filter
            )
        {

            var workflowStateCommand = await _workflowStateCommandService.SearchAsync(filter);

            if (workflowStateCommand == null)
            {
                return NotFound();
            }

            return Ok(workflowStateCommand);
        }

        /// <summary>
        /// Get a WorkflowStateCommand
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="id">The id of the WorkflowStateCommand that needs to be retrieved</param>
        /// <response code="404">Cluster not found</response>
        [HttpGet]
        [Route("v1/workflowStateCommand/{id}")]
        [SwaggerOperation("GetWorkflowStateCommand")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the WorkflowStateCommand was not found")]
        public async Task<IHttpActionResult> GetWorkflowStateCommand(
            Guid id)
        {
            var cmd = new GetByIdCommand
            {
                Id = id
            };

            var workflowStateCommand = await _workflowStateCommandService.GetAsync(cmd);

            if (workflowStateCommand == null) return NotFound();

            return Ok(workflowStateCommand);
        }

        /// <summary>
        /// Delete WorkflowStateCommand
        /// </summary>
        /// <remarks>Delete WorkflowStateCommand By Id</remarks>
        /// <param name="id">List of field ids that needs to be deleted</param>
        /// <response code="404">No field were found</response>
        [HttpDelete]
        [Route("v1/workflowStateCommand/{id}")]
        [SwaggerOperation("DeleteWorkflowStateCommand")]
        [SwaggerResponse(200, "Returns the number of Finding deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteWorkflowStateCommand(Guid id)
        {
            var cmd = new DeleteByIdCommand
            {
                Id = id
            };

            var deleted = await _workflowStateCommandService.DeleteAsync(cmd);

            if (deleted == null)
            {
                return NotFound();
            }

            return Ok(deleted);
        }

        /// <summary>
        /// Update an WorkflowStateCommand
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="cmd">Update an WorkflowStateCommand</param>
        /// <response code="404">WorkflowStateCommand not found</response>
        [HttpPut]
        [Route("v1/workflowStateCommand")]
        [SwaggerOperation("UpdateWorkflowStateCommand")]
        [SwaggerResponse(200, type: typeof(WorkflowStateCommandViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the WorkflowStateCommand was not found")]
        public async Task<IHttpActionResult> UpdateWorkflowStateCommand([FromBody] UpdateWorkflowStateCommandCommand cmd)
        {
            if (cmd == null)
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            var workflowStateCommand = await _workflowStateCommandService.UpdateAsync(cmd);

            if (workflowStateCommand == null)
            {
                return NotFound();
            }

            return Ok(workflowStateCommand);
        }
    }
}