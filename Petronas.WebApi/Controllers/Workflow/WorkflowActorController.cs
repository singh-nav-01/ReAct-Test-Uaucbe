using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Workflow.WorkflowActor;
using Petronas.Domain.Services.Workflow;
using Petronas.Domain.ViewModel.Workflow.WorkflowActor;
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
    public class WorkflowActorController : BaseController
    {
        private readonly IWorkflowActorService _workflowActorService;
        ///<Summary>
        /// 
        ///</Summary>
        public WorkflowActorController(IWorkflowActorService service)
        {
            _workflowActorService = service;
        }

        /// <summary>
        /// Create WorkflowActor
        /// </summary>
        /// <remarks></remarks>
        /// <param name="cmd">Create a  new WorkflowActor.</param>
        /// <response code="200">successful operation</response>
        [HttpPost]
        [Route("v1/WorkflowActor")]
        [SwaggerOperation("CreateWorkflowActor")]
        [SwaggerResponse(200, type: typeof(WorkflowActorViewModel))]
        public async Task<IHttpActionResult> CreateWorkflowActor([FromBody] CreateWorkflowActorCommand cmd)
        {
            if (cmd == null)
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            var workflowActor = await _workflowActorService.CreateAsync(cmd);

            return Ok(workflowActor);
        }

        /// <summary>
        /// Search WorkflowActor
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        /// <response code="404">No WorkflowActor found</response>
        [HttpPost]
        [Route("v1/WorkflowActor/filter")]
        [SwaggerOperation("SearchWorkflowActor")]
        [SwaggerResponse(200, type: typeof(WorkflowActorViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no WorkflowActor was not found")]
        public async Task<IHttpActionResult> SearchWorkflowActor(
            SearchWorkflowActorCommand filter)
        {

            var workflowActor = await _workflowActorService.SearchAsync(filter);

            if (workflowActor == null)
                return NotFound();

            return Ok(workflowActor);
        }

        /// <summary>
        /// Get a WorkflowActor
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="id">The id of the WorkflowActor that needs to be retrieved</param>
        /// <response code="404">Cluster not found</response>
        [HttpGet]
        [Route("v1/WorkflowActor/{id}")]
        [SwaggerOperation("GetWorkflowActor")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the WorkflowActor was not found")]
        public async Task<IHttpActionResult> GetWorkflowActor(
            Guid id)
        {
            var cmd = new GetByIdCommand
            {
                Id = id
            };

            var workflowActor = await _workflowActorService.GetAsync(cmd);

            if (workflowActor == null) return NotFound();

            return Ok(workflowActor);
        }

        /// <summary>
        /// Delete WorkflowActor
        /// </summary>
        /// <remarks>Delete WorkflowActor By Id</remarks>
        /// <param name="id">List of field ids that needs to be deleted</param>
        /// <response code="404">No field were found</response>
        [HttpDelete]
        [Route("v1/WorkflowActor/{id}")]
        [SwaggerOperation("DeleteWorkflowActor")]
        [SwaggerResponse(200, "Returns the number of Finding deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteWorkflowActor(Guid id)
        {
            var cmd = new DeleteByIdCommand
            {
                Id = id
            };

            var deleted = await _workflowActorService.DeleteAsync(cmd);

            if (deleted == null)
                return NotFound();

            return Ok(deleted);
        }

        /// <summary>
        /// Update an WorkflowActor
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="cmd">Update an WorkflowActor</param>
        /// <response code="404">WorkflowActor not found</response>
        [HttpPut]
        [Route("v1/WorkflowActor")]
        [SwaggerOperation("UpdateWorkflowActor")]
        [SwaggerResponse(200, type: typeof(WorkflowActorViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the WorkflowActor was not found")]
        public async Task<IHttpActionResult> UpdateWorkflowActor([FromBody] UpdateWorkflowActorCommand cmd)
        {
            if (cmd == null)
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            var workflowActor = await _workflowActorService.UpdateAsync(cmd);

            if (workflowActor == null)
                return NotFound();

            return Ok(workflowActor);
        }
    }
}