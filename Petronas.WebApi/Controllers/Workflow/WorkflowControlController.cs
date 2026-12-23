using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Workflow.WorkflowControl;
using Petronas.Domain.Services.Workflow;
using Petronas.Domain.ViewModel.Workflow.WorkflowControl;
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
    public class WorkflowControlController : BaseController
    {
        private readonly IWorkflowControlService _workflowControlService;
        ///<Summary>
        /// 
        ///</Summary>
        public WorkflowControlController(IWorkflowControlService service)
        {
            _workflowControlService = service;
        }

        /// <summary>
        /// Create WorkflowControl
        /// </summary>
        /// <remarks></remarks>
        /// <param name="body">Create a  new WorkflowControl.</param>
        /// <response code="200">successful operation</response>
        [HttpPost]
        [Route("v1/workflowControl")]
        [SwaggerOperation("CreateWorkflowControl")]
        [SwaggerResponse(200, type: typeof(WorkflowControlViewModel))]
        public async Task<IHttpActionResult> CreateWorkflowControl([FromBody] CreateWorkflowControlViewModel body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var cmd = new CreateWorkflowControlCommand
            {
                Name = body.Name,
                Description = body.Description,
                Type = body.Type,
                WorkflowConfigurationId = body.WorkflowConfigurationId
            };

            var workflowControl = await _workflowControlService.CreateAsync(cmd);

            return Ok(workflowControl);
        }


        /// <summary>
        /// Search WorkflowControl
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        /// <response code="404">No WorkflowControl found</response>
        [HttpPost]
        [Route("v1/workflowControl/filter")]
        [SwaggerOperation("SearchWorkflowControl")]
        [SwaggerResponse(200, type: typeof(WorkflowControlViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no WorkflowControl was not found")]
        public async Task<IHttpActionResult> SearchWorkflowControl(
            SearchWorkflowControlCommand filter
            )
        {

            var workflowControl = await _workflowControlService.SearchAsync(filter);

            if (workflowControl == null)
            {
                return NotFound();
            }

            return Ok(workflowControl);
        }

        /// <summary>
        /// Search WorkflowControl By StateId
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        /// <response code="404">No WorkflowControl found</response>
        [HttpPost]
        [Route("v1/workflowControl/SearchWorkflowControlByStateId")]
        [SwaggerOperation("SearchWorkflowControlByStateId")]
        [SwaggerResponse(200, type: typeof(WorkflowControlViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no WorkflowControl was not found")]
        public async Task<IHttpActionResult> SearchWorkflowControlByStateId(
            SearchWorkflowControlByStateIdCommand filter
        )
        {

            var workflowControl = await _workflowControlService.SearchByStateId(filter);

            if (workflowControl == null)
            {
                return NotFound();
            }

            return Ok(workflowControl);
        }

        /// <summary>
        /// Get a WorkflowControl
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="id">The id of the WorkflowControl that needs to be retrieved</param>
        /// <response code="404">Cluster not found</response>
        [HttpGet]
        [Route("v1/workflowControl/{id}")]
        [SwaggerOperation("GetWorkflowControl")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the WorkflowControl was not found")]
        public async Task<IHttpActionResult> GetWorkflowControl(
            Guid id)
        {
            var cmd = new GetByIdCommand
            {
                Id = id
            };

            var workflowControl = await _workflowControlService.GetAsync(cmd);

            if (workflowControl == null) return NotFound();

            return Ok(workflowControl);
        }

        /// <summary>
        /// Delete WorkflowControl
        /// </summary>
        /// <remarks>Delete WorkflowControl By Id</remarks>
        /// <param name="id">List of field ids that needs to be deleted</param>
        /// <response code="404">No field were found</response>
        [HttpDelete]
        [Route("v1/workflowControl/{id}")]
        [SwaggerOperation("DeleteWorkflowControl")]
        [SwaggerResponse(200, "Returns the number of Finding deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteWorkflowControl(Guid id)
        {
            var cmd = new DeleteByIdCommand
            {
                Id = id
            };

            var deleted = await _workflowControlService.DeleteAsync(cmd);

            if (deleted == null)
            {
                return NotFound();
            }

            return Ok(deleted);
        }

        /// <summary>
        /// Update an WorkflowControl
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="body">Update an WorkflowControl</param>
        /// <response code="404">WorkflowControl not found</response>
        [HttpPut]
        [Route("v1/workflowControl")]
        [SwaggerOperation("UpdateWorkflowControl")]
        [SwaggerResponse(200, type: typeof(WorkflowControlViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the WorkflowControl was not found")]
        public async Task<IHttpActionResult> UpdateWorkflowControl([FromBody] UpdateWorkflowControlViewModel body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var cmd = new UpdateWorkflowControlCommand
            {
                Id = body.Id,
                Name = body.Name,
                Description = body.Description,
                Type = body.Type,
                WorkflowConfigurationId = body.WorkflowConfigurationId
            };

            var workflowControl = await _workflowControlService.UpdateAsync(cmd);

            if (workflowControl == null)
            {
                return NotFound();
            }

            return Ok(workflowControl);
        }
    }
}