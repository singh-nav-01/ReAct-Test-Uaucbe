using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Workflow.WorkflowStateEmail;
using Petronas.Domain.Services.Workflow;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateEmail;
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
    public class WorkflowStateEmailController : BaseController
    {
        private readonly IWorkflowStateEmailService _workflowStateEmailervice;
        ///<Summary>
        /// 
        ///</Summary>
        public WorkflowStateEmailController(IWorkflowStateEmailService service)
        {
            _workflowStateEmailervice = service;
        }

        /// <summary>
        /// Create WorkflowStateEmail
        /// </summary>
        /// <remarks></remarks>
        /// <param name="body">Create a  new WorkflowStateEmail.</param>
        /// <response code="200">successful operation</response>
        [HttpPost]
        [Route("v1/workflowStateEmail")]
        [SwaggerOperation("CreateWorkflowStateEmail")]
        [SwaggerResponse(200, type: typeof(WorkflowStateEmailViewModel))]
        public async Task<IHttpActionResult> CreateWorkflowStateEmail([FromBody] CreateWorkflowStateEmailViewModel body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var cmd = new CreateWorkflowStateEmailCommand
            {
                WorkflowStateId = body.WorkflowStateId,
                Name = body.Name,
                Description = body.Description,
                Subject = body.Subject,
                Body = body.Body,
                CustomImplementation = body.CustomImplementation,
                EmailTemplateId = body.EmailTemplateId,
                WorkflowActorIds = body.WorkflowActorIds,
                WorkflowActorCcIds = body.WorkflowActorCcIds
            };

            var workflowStateEmail = await _workflowStateEmailervice.CreateAsync(cmd);

            return Ok(workflowStateEmail);
        }


        /// <summary>
        /// Search WorkflowStateEmail
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        /// <response code="404">No WorkflowStateEmail found</response>
        [HttpPost]
        [Route("v1/workflowStateEmail/filter")]
        [SwaggerOperation("SearchWorkflowStateEmail")]
        [SwaggerResponse(200, type: typeof(WorkflowStateEmailViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no WorkflowStateEmail was not found")]
        public async Task<IHttpActionResult> SearchWorkflowStateEmail(
            SearchWorkflowStateEmailCommand filter
            )
        {

            var workflowStateEmail = await _workflowStateEmailervice.SearchAsync(filter);

            if (workflowStateEmail == null)
            {
                return NotFound();
            }

            return Ok(workflowStateEmail);
        }

        /// <summary>
        /// Get a WorkflowStateEmail
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="id">The id of the WorkflowStateEmail that needs to be retrieved</param>
        /// <response code="404">Cluster not found</response>
        [HttpGet]
        [Route("v1/workflowStateEmail/{id}")]
        [SwaggerOperation("GetWorkflowStateEmail")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the WorkflowStateEmail was not found")]
        public async Task<IHttpActionResult> GetWorkflowStateEmail(
            Guid id)
        {
            var cmd = new GetByIdCommand
            {
                Id = id
            };

            var workflowStateEmail = await _workflowStateEmailervice.GetAsync(cmd);

            if (workflowStateEmail == null) return NotFound();

            return Ok(workflowStateEmail);
        }

        /// <summary>
        /// Delete WorkflowStateEmail
        /// </summary>
        /// <remarks>Delete WorkflowStateEmail By Id</remarks>
        /// <param name="id">List of field ids that needs to be deleted</param>
        /// <response code="404">No field were found</response>
        [HttpDelete]
        [Route("v1/workflowStateEmail/{id}")]
        [SwaggerOperation("DeleteWorkflowStateEmail")]
        [SwaggerResponse(200, "Returns the number of Finding deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteWorkflowStateEmail(Guid id)
        {
            var cmd = new DeleteByIdCommand
            {
                Id = id
            };

            var deleted = await _workflowStateEmailervice.DeleteAsync(cmd);

            if (deleted == null)
            {
                return NotFound();
            }

            return Ok(deleted);
        }

        /// <summary>
        /// Update an WorkflowStateEmail
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="body">Update an WorkflowStateEmail</param>
        /// <response code="404">WorkflowStateEmail not found</response>
        [HttpPut]
        [Route("v1/workflowStateEmail")]
        [SwaggerOperation("UpdateWorkflowStateEmail")]
        [SwaggerResponse(200, type: typeof(WorkflowStateEmailViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the WorkflowStateEmail was not found")]
        public async Task<IHttpActionResult> UpdateWorkflowStateEmail([FromBody] UpdateWorkflowStateEmailViewModel body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var cmd = new UpdateWorkflowStateEmailCommand
            {
                Id = body.Id,
                WorkflowStateId = body.WorkflowStateId,
                Name = body.Name,
                Description = body.Description,
                Subject = body.Subject,
                Body = body.Body,
                CustomImplementation = body.CustomImplementation,
                EmailTemplateId = body.EmailTemplateId,
                WorkflowActorIds = body.WorkflowActorIds,
                WorkflowActorCcIds = body.WorkflowActorCcIds
            };

            var workflowStateEmail = await _workflowStateEmailervice.UpdateAsync(cmd);

            if (workflowStateEmail == null)
            {
                return NotFound();
            }

            return Ok(workflowStateEmail);
        }
    }
}