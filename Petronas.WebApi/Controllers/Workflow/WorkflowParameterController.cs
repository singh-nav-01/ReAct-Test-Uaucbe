using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Workflow.WorkflowParameter;
using Petronas.Domain.Services.Workflow;
using Petronas.Domain.ViewModel.Workflow.WorkflowParameter;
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
    public class WorkflowParameterController : BaseController
    {
        private readonly IWorkflowParameterService _workflowParameterService;
        ///<Summary>
        /// 
        ///</Summary>
        public WorkflowParameterController(IWorkflowParameterService service)
        {
            _workflowParameterService = service;
        }

        /// <summary>
        /// Create WorkflowParameter
        /// </summary>
        /// <remarks></remarks>
        /// <param name="body">Create a  new WorkflowParameter.</param>
        /// <response code="200">successful operation</response>
        [HttpPost]
        [Route("v1/WorkflowParameter")]
        [SwaggerOperation("CreateWorkflowParameter")]
        [SwaggerResponse(200, type: typeof(WorkflowParameterViewModel))]
        public async Task<IHttpActionResult> CreateWorkflowParameter([FromBody] CreateWorkflowParameterViewModel body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var cmd = new CreateWorkflowParameterCommand
            {
                Id = body.Id,
                Name = body.Name,
                Description = body.Description,
                CustomImplementation = body.CustomImplementation,
                WorkflowConfigurationId = body.WorkflowConfigurationId
            };

            var workflowParameter = await _workflowParameterService.CreateAsync(cmd);

            return Ok(workflowParameter);
        }


        /// <summary>
        /// Search WorkflowParameter
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        /// <response code="404">No WorkflowParameter found</response>
        [HttpPost]
        [Route("v1/WorkflowParameter/filter")]
        [SwaggerOperation("SearchWorkflowParameter")]
        [SwaggerResponse(200, type: typeof(WorkflowParameterViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no WorkflowParameter was not found")]
        public async Task<IHttpActionResult> SearchWorkflowParameter(
            SearchWorkflowParameterCommand filter
            )
        {

            var workflowParameter = await _workflowParameterService.SearchAsync(filter);

            if (workflowParameter == null)
            {
                return NotFound();
            }

            return Ok(workflowParameter);
        }

        /// <summary>
        /// Get a WorkflowParameter
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="id">The id of the WorkflowParameter that needs to be retrieved</param>
        /// <response code="404">Cluster not found</response>
        [HttpGet]
        [Route("v1/WorkflowParameter/{id}")]
        [SwaggerOperation("GetWorkflowParameter")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the WorkflowParameter was not found")]
        public async Task<IHttpActionResult> GetWorkflowParameter(
            Guid id)
        {
            var cmd = new GetByIdCommand
            {
                Id = id
            };

            var workflowParameter = await _workflowParameterService.GetAsync(cmd);

            if (workflowParameter == null) return NotFound();

            return Ok(workflowParameter);
        }

        /// <summary>
        /// Delete WorkflowParameter
        /// </summary>
        /// <remarks>Delete WorkflowParameter By Id</remarks>
        /// <param name="id">List of field ids that needs to be deleted</param>
        /// <response code="404">No field were found</response>
        [HttpDelete]
        [Route("v1/WorkflowParameter/{id}")]
        [SwaggerOperation("DeleteWorkflowParameter")]
        [SwaggerResponse(200, "Returns the number of Finding deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteWorkflowParameter(Guid id)
        {
            var cmd = new DeleteByIdCommand
            {
                Id = id
            };

            var deleted = await _workflowParameterService.DeleteAsync(cmd);

            if (deleted == null)
            {
                return NotFound();
            }

            return Ok(deleted);
        }

        /// <summary>
        /// Update an WorkflowParameter
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="body">Update an WorkflowParameter</param>
        /// <response code="404">WorkflowParameter not found</response>
        [HttpPut]
        [Route("v1/WorkflowParameter")]
        [SwaggerOperation("UpdateWorkflowParameter")]
        [SwaggerResponse(200, type: typeof(WorkflowParameterViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the WorkflowParameter was not found")]
        public async Task<IHttpActionResult> UpdateWorkflowParameter([FromBody] UpdateWorkflowParameterViewModel body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var cmd = new UpdateWorkflowParameterCommand
            {
                Id = body.Id,
                Name = body.Name,
                Description = body.Description,
                CustomImplementation = body.CustomImplementation,
                WorkflowConfigurationId = body.WorkflowConfigurationId
            };

            var workflowParameter = await _workflowParameterService.UpdateAsync(cmd);

            if (workflowParameter == null)
            {
                return NotFound();
            }

            return Ok(workflowParameter);
        }
    }
}