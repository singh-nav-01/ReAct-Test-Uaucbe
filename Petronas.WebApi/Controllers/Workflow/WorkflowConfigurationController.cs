using Petronas.Core.Helpers;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Workflow.WorkflowConfiguration;
using Petronas.Domain.Services.Workflow;
using Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration;
using Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration.WorkflowImportExport;
using Petronas.Model.Entities.Workflow;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.Workflow
{
    ///<Summary>
    /// 
    ///</Summary>
    public class WorkflowConfigurationController : BaseController
    {
        private readonly IWorkflowConfigurationService _workflowConfigurationService;
        ///<Summary>
        /// 
        ///</Summary>
        public WorkflowConfigurationController(IWorkflowConfigurationService service)
        {
            _workflowConfigurationService = service;
        }

        /// <summary>
        /// Create WorkflowConfiguration
        /// </summary>
        /// <remarks></remarks>
        /// <param name="body">Create a  new WorkflowConfiguration.</param>
        /// <response code="200">successful operation</response>
        [HttpPost]
        [Route("v1/WorkflowConfiguration")]
        [SwaggerOperation("CreateWorkflowConfiguration")]
        [SwaggerResponse(200, type: typeof(WorkflowConfigurationViewModel))]
        public async Task<IHttpActionResult> CreateWorkflowConfiguration([FromBody] CreateWorkflowConfigurationViewModel body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var cmd = new CreateWorkflowConfigurationCommand
            {
                Id = body.Id,
                Name = body.Name,
                Description = body.Description
            };

            var workflowConfiguration = await _workflowConfigurationService.CreateAsync(cmd);

            return Ok(workflowConfiguration);
        }


        /// <summary>
        /// Search WorkflowConfiguration
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        /// <response code="404">No WorkflowConfiguration found</response>
        [HttpPost]
        [Route("v1/WorkflowConfiguration/filter")]
        [SwaggerOperation("SearchWorkflowConfiguration")]
        [SwaggerResponse(200, type: typeof(WorkflowConfigurationViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no WorkflowConfiguration was not found")]
        public async Task<IHttpActionResult> SearchWorkflowConfiguration(
            SearchWorkflowConfigurationCommand filter
            )
        {

            var workflowConfiguration = await _workflowConfigurationService.SearchAsync(filter);

            if (workflowConfiguration == null)
            {
                return NotFound();
            }

            return Ok(workflowConfiguration);
        }

        /// <summary>
        /// Get a WorkflowConfiguration
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="id">The id of the WorkflowConfiguration that needs to be retrieved</param>
        /// <response code="404">Cluster not found</response>
        [HttpGet]
        [Route("v1/WorkflowConfiguration/{id}")]
        [SwaggerOperation("GetWorkflowConfiguration")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the WorkflowConfiguration was not found")]
        public async Task<IHttpActionResult> GetWorkflowConfiguration(
            Guid id)
        {
            var cmd = new GetByIdCommand
            {
                Id = id
            };

            var workflowConfiguration = await _workflowConfigurationService.GetAsync(cmd);

            if (workflowConfiguration == null) return NotFound();

            return Ok(workflowConfiguration);
        }

        /// <summary>
        /// Get a WorkflowConfiguration
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="id">The id of the WorkflowConfiguration that needs to be retrieved</param>
        /// <response code="404">Cluster not found</response>
        [HttpGet]
        [Route("v1/WorkflowConfiguration/CheckCanDeleteWorkflowConfiguration/{id}")]
        [SwaggerOperation("CheckCanDeleteWorkflowConfiguration")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the WorkflowConfiguration was not found")]
        public async Task<IHttpActionResult> CheckCanDeleteWorkflowConfiguration(
            Guid id)
        {
            var cmd = new CheckCanDeleteWorkflowConfigurationCommand
            {
                Id = id
            };

            var workflowConfiguration = await _workflowConfigurationService.CheckCanDeleteWorkflowConfiguration(cmd);
            return Ok(workflowConfiguration);
        }

        /// <summary>
        /// Delete WorkflowConfiguration
        /// </summary>
        /// <remarks>Delete WorkflowConfiguration By Id</remarks>
        /// <param name="id">List of field ids that needs to be deleted</param>
        /// <response code="404">No field were found</response>
        [HttpDelete]
        [Route("v1/WorkflowConfiguration/{id}")]
        [SwaggerOperation("DeleteWorkflowConfiguration")]
        [SwaggerResponse(200, "Returns the number of Finding deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteWorkflowConfiguration(Guid id)
        {
            var cmd = new DeleteByIdCommand
            {
                Id = id
            };

            var deleted = await _workflowConfigurationService.DeleteAsync(cmd);

            if (deleted == null)
            {
                return NotFound();
            }

            return Ok(deleted);
        }

        /// <summary>
        /// Update an WorkflowConfiguration
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="body">Update an WorkflowConfiguration</param>
        /// <response code="404">WorkflowConfiguration not found</response>
        [HttpPut]
        [Route("v1/WorkflowConfiguration")]
        [SwaggerOperation("UpdateWorkflowConfiguration")]
        [SwaggerResponse(200, type: typeof(WorkflowConfigurationViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the WorkflowConfiguration was not found")]
        public async Task<IHttpActionResult> UpdateWorkflowConfiguration([FromBody] UpdateWorkflowConfigurationViewModel body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var cmd = new UpdateWorkflowConfigurationCommand
            {
                Id = body.Id,
                Name = body.Name,
                Description = body.Description
            };

            var workflowConfiguration = await _workflowConfigurationService.UpdateAsync(cmd);

            if (workflowConfiguration == null)
            {
                return NotFound();
            }

            return Ok(workflowConfiguration);
        }

        /// <summary>
        /// Get a WorkflowConfiguration for export
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="model">The id of the WorkflowConfiguration that needs to be retrieved</param>
        /// <response code="404">Cluster not found</response>
        [HttpPost]
        [Route("v1/WorkflowConfiguration/ExportWorkflowConfiguration/")]
        [SwaggerOperation("ExportWorkflowConfiguration")]
        public async Task<IHttpActionResult> ExportWorkflowConfiguration([FromBody] UpdateWorkflowConfigurationViewModel model)
        {
            try
            {
                var command = new WorkflowExportCommand
                {
                    WorkflowConfigurationIds = model.Ids
                };

                var serviceResult = await _workflowConfigurationService.ExportAsync(command);

                var stream = new MemoryStream();

                ExportToExcel(serviceResult, stream);
                // processing the stream.

                var result = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new ByteArrayContent(stream.ToArray())
                };
                result.Content.Headers.ContentDisposition =
                    new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment")
                    {
                        FileName = "WorkflowInformation.xlsx"
                    };
                result.Content.Headers.ContentType =
                    new MediaTypeHeaderValue("application/octet-stream");

                var response = ResponseMessage(result);

                return response;
            }
            catch (Exception ex)
            {
                return NotFound();
            }
        }

        /// <summary>
        /// Import workflow data from excel file
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <response code="404">Cluster not found</response>
        [HttpPost]
        [Route("v1/WorkflowConfiguration/ImportWorkflowConfiguration/")]
        [SwaggerOperation("ImportWorkflowConfiguration")]
        public async Task<IHttpActionResult> ImportWorkflowConfiguration()
        {
            try
            {
                if (!Request.Content.IsMimeMultipartContent())
                    throw new HttpResponseException(HttpStatusCode.UnsupportedMediaType);

                var provider = new MultipartMemoryStreamProvider();
                await Request.Content.ReadAsMultipartAsync(provider);

                foreach (var file in provider.Contents)
                {
                    var filename = file.Headers.ContentDisposition.FileName.Trim('\"');
                    var buffer = await file.ReadAsByteArrayAsync();

                    var memoryStream = new MemoryStream(buffer);

                    var command = new WorkflowImportCommand()
                    {
                        ExcelFileStream = memoryStream
                    };

                    var result = await _workflowConfigurationService.ImportAsync(command);

                    if (result)
                    {
                        return Ok(result);
                    }
                    else
                    {
                        return InternalServerError();
                    }
                    //Do whatever you want with filename and its binary data.
                }

                return Ok();
            }
            catch (Exception ex)
            {
                return NotFound();
            }
        }

        #region Private Methods

        private static void ExportToExcel(WorkflowExportModel model, MemoryStream memoryStream)
        {
            var baseColumns = new List<string>
            {
                "Id",
                "IsDeleted"
            };
            var configurationColumns = typeof(WorkflowConfiguration).GetProperties()
                .Where(t => !t.GetGetMethod().IsVirtual || baseColumns.Contains(t.Name))
                .ToDictionary(t => t.Name, t => t.Name);
            ExcelHelper.ExportToExcel(model.WorkflowConfigurations, memoryStream, "Configuration",
                configurationColumns);

            var actorColumns = typeof(WorkflowActor).GetProperties()
                .Where(t => !t.GetGetMethod().IsVirtual || baseColumns.Contains(t.Name))
                .ToDictionary(t => t.Name, t => t.Name);
            ExcelHelper.ExportToExcel(model.WorkflowActors, memoryStream, "Actor",
                actorColumns, true);

            var paramColumns = typeof(WorkflowParameter).GetProperties()
                .Where(t => !t.GetGetMethod().IsVirtual || baseColumns.Contains(t.Name))
                .ToDictionary(t => t.Name, t => t.Name);

            ExcelHelper.ExportToExcel(model.WorkflowParameters, memoryStream, "Parameter",
                paramColumns, true);

            var controlColumns = typeof(WorkflowControl).GetProperties()
                .Where(t => !t.GetGetMethod().IsVirtual || baseColumns.Contains(t.Name))
                .ToDictionary(t => t.Name, t => t.Name);

            ExcelHelper.ExportToExcel(model.WorkflowControls, memoryStream, "Control", controlColumns, true);

            var stateColumns = typeof(WorkflowState).GetProperties()
                .Where(t => !t.GetGetMethod().IsVirtual || baseColumns.Contains(t.Name))
                .ToDictionary(t => t.Name, t => t.Name);
            ExcelHelper.ExportToExcel(model.WorkflowStates, memoryStream, "State", stateColumns, true);

            var stateControlColumns = typeof(WorkflowStateControl).GetProperties()
                .Where(t => !t.GetGetMethod().IsVirtual || baseColumns.Contains(t.Name))
                .ToDictionary(t => t.Name, t => t.Name);
            ExcelHelper.ExportToExcel(model.WorkflowStateControls, memoryStream, "StateControl", stateControlColumns,
                true);

            var stateControlAuthorizeRoleColumns = typeof(WorkflowStateControlAuthorize).GetProperties()
                .Where(t => !t.GetGetMethod().IsVirtual || baseColumns.Contains(t.Name))
                .ToDictionary(t => t.Name, t => t.Name);
            ExcelHelper.ExportToExcel(model.WorkflowStateControlAuthorizes, memoryStream, "StateControlAuthorize",
                stateControlAuthorizeRoleColumns, true);

            var commandColumns = typeof(WorkflowStateCommand).GetProperties()
                .Where(t => !t.GetGetMethod().IsVirtual || baseColumns.Contains(t.Name))
                .ToDictionary(t => t.Name, t => t.Name);
            ExcelHelper.ExportToExcel(model.WorkflowCommands, memoryStream, "Command", commandColumns, true);

            var commandAuthorizeRoleColumns = typeof(WorkflowStateCommandAuthorize).GetProperties()
                .Where(t => !t.GetGetMethod().IsVirtual || baseColumns.Contains(t.Name))
                .ToDictionary(t => t.Name, t => t.Name);
            ExcelHelper.ExportToExcel(model.WorkflowCommandAuthorizes, memoryStream, "CommandAuthorize",
                commandAuthorizeRoleColumns, true);

            var stateTaskColumns = typeof(WorkflowStateTask).GetProperties()
                .Where(t => !t.GetGetMethod().IsVirtual || baseColumns.Contains(t.Name))
                .ToDictionary(t => t.Name, t => t.Name);
            ExcelHelper.ExportToExcel(model.WorkflowStateTasks, memoryStream, "StateTask", stateTaskColumns, true);

            var workflowStateTaskAuthorizeRoleColumns = typeof(WorkflowStateTaskAuthorize).GetProperties()
                .Where(t => !t.GetGetMethod().IsVirtual || baseColumns.Contains(t.Name))
                .ToDictionary(t => t.Name, t => t.Name);

            ExcelHelper.ExportToExcel(model.WorkflowStateTaskAuthorizes, memoryStream, "StateTaskAuthorize",
                workflowStateTaskAuthorizeRoleColumns, true);

            var emailColumns = typeof(WorkflowStateEmail).GetProperties()
                .Where(t => !t.GetGetMethod().IsVirtual || baseColumns.Contains(t.Name))
                .ToDictionary(t => t.Name, t => t.Name);
            ExcelHelper.ExportToExcel(model.WorkflowStateEmails, memoryStream, "StateEmail", emailColumns, true);

            var emailAuthorizeColumns = typeof(WorkflowStateEmailAuthorize).GetProperties()
                .Where(t => !t.GetGetMethod().IsVirtual || baseColumns.Contains(t.Name))
                .ToDictionary(t => t.Name, t => t.Name);

            ExcelHelper.ExportToExcel(model.WorkflowStateEmailAuthorizes, memoryStream, "StateEmailAuthorize",
                emailAuthorizeColumns, true);
        }

        #endregion

    }
}