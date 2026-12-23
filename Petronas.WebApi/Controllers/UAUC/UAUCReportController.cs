using Petronas.Core.Common;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.AFWE;
using Petronas.Domain.Commands.AISC;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Services.UAUC;
using Petronas.Domain.ViewModel.UAUC;
using Petronas.WebApi.Filters;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers
{
    ///<Summary>
    /// 
    ///</Summary>
    public class UaucReportController : BaseController
    {
        private readonly IUaucReportService _uaucReportService;
        ///<Summary>
        /// 
        ///</Summary>
        public UaucReportController(IUaucReportService service)
        {
            _uaucReportService = service;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [Authorization(Rights = Constant.UAUC.AccessRights.CreateUAUCReport)]
        [HttpPost]
        [Route("v1/uaucReport")]
        [SwaggerOperation("CreateUAUCReport")]
        public async Task<IHttpActionResult> CreateUAUCReport([FromBody] UAUCReportCreateCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            body.CorrectionImmediateActionStatusId = Guid.Empty;
            body.WorkflowInstanceId = Guid.Empty;

            var uaucReport = await _uaucReportService.CreateAsync(body);

            return Ok(uaucReport);
        }
        [HttpPost]
        [Route("v1/aisc/uaucReport")]
        [SwaggerOperation("AISC_CreateUAUCReport")]
        public async Task<IHttpActionResult> AiscCreateUAUCReport([FromBody] AiscUaucCreateCommand command)
        {
            if (command == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var result = await _uaucReportService.AiscUaucCreateAsync(command);
            if (result.IsSuccess)
            {
                return await GetUAUCReport(result.Data);
            }
            else
            {
                return Ok(result);
            }
        }

        [HttpPost]
        [Route("v1/afwe/uaucReport")]
        [SwaggerOperation("AFWE_CreateUAUCReport")]
        public async Task<IHttpActionResult> AfweCreateUAUCReport([FromBody] AfweUaucCreateCommand command)
        {
            if (command == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var result = await _uaucReportService.AfweUaucCreateAsync(command);
            if (result.IsSuccess)
            {
                return await GetUAUCReport(result.Data);
            }
            else
            {
                return Ok(result);
            }
        }

        ///<Summary>
        /// 
        ///</Summary>
        [Authorization(Rights = Constant.UAUC.AccessRights.ReadSearchViewUAUCReport)]
        [HttpPost]
        [Route("v1/uaucReport/filter")]
        [SwaggerOperation("SearchUAUCReport")]
        [SwaggerResponse(200, type: typeof(UaucReportViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no UAUCReport was not found")]
        public async Task<IHttpActionResult> SearchUAUCReport([FromBody] UAUCReportSearchCommand filter)
        {

            var uaucReports = await _uaucReportService.SearchAsync(filter);

            if (uaucReports == null)
            {
                return NotFound();
            }

            return Ok(uaucReports);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [Authorization(Rights = Constant.UAUC.AccessRights.ReadSearchViewUAUCReport)]
        [HttpGet]
        [Route("v1/uaucReport/{id}")]
        [SwaggerOperation("GetUAUCReport")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the UAUCReport was not found")]
        public async Task<IHttpActionResult> GetUAUCReport(
            Guid id)
        {
            var cmd = new GetByIdCommand
            {
                Id = id
            };

            var uaucReport = await _uaucReportService.GetAsync(cmd);

            if (uaucReport == null) return NotFound();

            return Ok(uaucReport);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [Authorization(Rights = Constant.UAUC.AccessRights.DeleteUAUCReport)]
        [HttpDelete]
        [Route("v1/uaucReport/{id}")]
        [SwaggerOperation("DeleteUAUCReport")]
        [SwaggerResponse(200, "Returns the number of UAUCReport deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteUAUCReport(Guid id)
        {
            var cmd = new UAUCReportDeleteByIdCommand
            {
                Id = id
            };

            var deleted = await _uaucReportService.DeleteAsync(cmd);

            return Ok(deleted);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [Authorization(Rights = Constant.UAUC.AccessRights.UpdateUAUCReport)]
        [HttpPut]
        [Route("v1/uaucReport")]
        [SwaggerOperation("UpdateUAUCReport")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the UAUCReport was not found")]
        public async Task<IHttpActionResult> UpdateUAUCReport([FromBody] UAUCReportUpdateCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            body.CorrectionImmediateActionStatusId = Guid.Empty;
            body.WorkflowInstanceId = Guid.Empty;

            var uaucReport = await _uaucReportService.UpdateAsync(body);

            return Ok(uaucReport);
        }

        /// <summary>
        /// Get a UAUCReport
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="id">The id of the UAUCReport that needs to be retrieved</param>
        /// <response code="404">Cluster not found</response>
        [HttpGet]
        [Route("v1/uaucReport/{id}/GetMultipleWorkflowHistoryTrackingModel")]
        [SwaggerOperation("GetUAUCReport")]
        [SwaggerResponse(200, type: typeof(UaucReportViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the UAUCReport was not found")]
        public async Task<IHttpActionResult> GetMultipleWorkflowHistoryTrackingModel(Guid id)
        {
            var cmd = new GetUAUCReportMultipleWorkflowHistoryTrackingModelCommand
            {
                Id = id
            };

            var result = await _uaucReportService.GetUAUCReportMultipleWorkflowHistoryTrackingModelAsync(cmd);

            if (result == null) return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Get a UAUCReport
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="id">The id of the UAUCReport that needs to be retrieved</param>
        /// <response code="404">Cluster not found</response>
        [HttpGet]
        [Route("v1/uaucReport/{id}/GetMultipleWorkflowWorkflowTrackingModel")]
        [SwaggerOperation("GetUAUCReport")]
        [SwaggerResponse(200, type: typeof(UaucReportViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the UAUCReport was not found")]
        public async Task<IHttpActionResult> GetMultipleWorkflowWorkflowTrackingModel(Guid id)
        {
            var cmd = new GetUAUCReportMultipleWorkflowWorkflowTrackingModelCommand
            {
                Id = id
            };

            var result = await _uaucReportService.GetUAUCReportMultipleWorkflowWorkflowTrackingModelAsync(cmd);

            if (result == null) return NotFound();

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [Authorization(Rights = Constant.UAUC.AccessRights.EndorseRevertUAUCReport)]
        [HttpPost]
        [Route("v1/uaucReport/Revert")]
        [SwaggerOperation("RevertUAUCReport")]
        [SwaggerResponse(200, type: typeof(UAUCReportRevertCommand))]
        public async Task<IHttpActionResult> RevertUAUCReport([FromBody] UAUCReportRevertCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var uaucReport = await _uaucReportService.RevertAsync(body);

            return Ok(uaucReport);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [Authorization(Rights = Constant.UAUC.AccessRights.EndorseRevertUAUCReport)]
        [HttpPost]
        [Route("v1/uaucReport/Reject")]
        [SwaggerOperation("RejectUAUCReport")]
        [SwaggerResponse(200, type: typeof(UAUCReportRejectCommand))]
        public async Task<IHttpActionResult> RejectUAUCReport([FromBody] UAUCReportRejectCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var uaucReport = await _uaucReportService.RejectAsync(body);

            return Ok(uaucReport);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [Authorization(Rights = Constant.UAUC.AccessRights.EndorseRevertUAUCReport)]
        [HttpPost]
        [Route("v1/uaucReport/Endorse")]
        [SwaggerOperation("EndorseUAUCReport")]
        [SwaggerResponse(200, type: typeof(UAUCReportEndorseCommand))]
        public async Task<IHttpActionResult> EndorseUAUCReport([FromBody] UAUCReportEndorseCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var uaucReport = await _uaucReportService.EndorseAsync(body);

            return Ok(uaucReport);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [Authorization(Rights = Constant.UAUC.AccessRights.EndorseRevertUAUCReport)]
        [HttpPost]
        [Route("v1/uaucReport/Forward")]
        [SwaggerOperation("ForwardUAUCReport")]
        [SwaggerResponse(200, type: typeof(UAUCReportForwardCommand))]
        public async Task<IHttpActionResult> ForwardUAUCReport([FromBody] UAUCReportForwardCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var uaucReport = await _uaucReportService.ForwardAsync(body);

            return Ok(uaucReport);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [Authorization(Rights = Constant.UAUC.AccessRights.EndorseRevertUAUCReport)]
        [HttpPost]
        [Route("v1/uaucReport/Confirm")]
        [SwaggerOperation("ConfirmUAUCReport")]
        [SwaggerResponse(200, type: typeof(UAUCReportConfirmCommand))]
        public async Task<IHttpActionResult> ConfirmUAUCReport([FromBody] UAUCReportConfirmCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var uaucReport = await _uaucReportService.ConfirmAsync(body);

            return Ok(uaucReport);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [Authorization(Rights = Constant.UAUC.AccessRights.CloseUAUCReport)]
        [HttpPost]
        [Route("v1/uaucReport/Close")]
        [SwaggerOperation("CloseUAUCReport")]
        [SwaggerResponse(200, type: typeof(UAUCReportCloseCommand))]
        public async Task<IHttpActionResult> CloseUAUCReport([FromBody] UAUCReportCloseCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var uaucReport = await _uaucReportService.CloseAsync(body);

            return Ok(uaucReport);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/uaucReport/cancel")]
        [SwaggerOperation("CancelUaucReport")]
        [SwaggerResponse(200, type: typeof(UAUCReportCancelCommand))]
        public async Task<IHttpActionResult> CancelUAUCReport([FromBody] UAUCReportCancelCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var uaucReport = await _uaucReportService.CancelAsync(body);

            return Ok(uaucReport);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [Authorization(Rights = Constant.UAUC.AccessRights.EndorseRevertUAUCReport)]
        [HttpPost]
        [Route("v1/uaucReport/EndorseInSearch")]
        [SwaggerOperation("EndorseUAUCReportInSearch")]
        [SwaggerResponse(200, type: typeof(EndorseInSearchCommand))]
        public async Task<IHttpActionResult> EndorseUAUCReportInSearch(
            [FromBody] List<UaucReportForEndorserModel> uacReport)
        {
            var reportEndorseCommand = new EndorseInSearchCommand();
            reportEndorseCommand.Items = uacReport;
            var uaucReport = await _uaucReportService.EndorseInSearchAsync(reportEndorseCommand);

            return Ok(uaucReport);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/uaucReport/CheckAllFindingActionItemClose")]
        [SwaggerOperation("CheckAllFindingActionItemClose")]
        [SwaggerResponse(200, type: typeof(CheckAllFindingActionItemCloseCommand))]
        public async Task<IHttpActionResult> CheckAllFindingActionItemClose([FromBody] CheckAllFindingActionItemCloseCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var checkClose = await _uaucReportService.CheckAllFindingActionItemClose(body);

            return Ok(checkClose);
        }

        /// <summary>
        /// Report Notification Listing
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [Authorization(Rights = Constant.UAUC.AccessRights.ReadSearchViewUAUCReport)]
        [HttpPost]
        [Route("v1/uaucReport/notificationList")]
        [SwaggerOperation("Notification Listing")]
        [SwaggerResponse(200, type: typeof(UaucReportViewNotificationModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no UAUCReport was not found")]
        public async Task<IHttpActionResult> ReportNotificationListing([FromBody] NotificationListingCommand filter)
        {

            var uaucReports = await _uaucReportService.NotificationhAsync(filter);

            if (uaucReports == null)
            {
                return NotFound();
            }

            return Ok(uaucReports);
        }

        /// <summary>
        /// Delete Notification
        /// </summary>
        [Authorization(Rights = Constant.UAUC.AccessRights.ReadSearchViewUAUCReport)]
        [HttpPost]
        [Route("v1/uaucReport/deleteNotification")]
        [SwaggerOperation("Delete Notification")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If Notification was not deleted")]
        public async Task<IHttpActionResult> DeleteNotification([FromBody] List<DeleteNotificationViewModel> notificationHandle)
        {
            var listWorkFlowHistoryId = new List<Guid>();
            var listIsDeleteNotification = new List<bool?>();

            foreach (var not in notificationHandle)
            {
                listWorkFlowHistoryId.Add(not.WorkFlowHistoryId);
                listIsDeleteNotification.Add(not.IsDeleteNotification);
            }

            var deleteNotificationCommand = new DeleteNotificationCommand();

            deleteNotificationCommand.WorkFlowHistoryIds = listWorkFlowHistoryId;
            deleteNotificationCommand.IsDeleteNotifications = listIsDeleteNotification;


            var uaucReport = await _uaucReportService.DeleteNotificationAsync(deleteNotificationCommand);

            return Ok(uaucReport);
        }

        /// <summary>
        /// Remark Read Notification
        /// </summary>
        [Authorization(Rights = Constant.UAUC.AccessRights.ReadSearchViewUAUCReport)]
        [HttpPost]
        [Route("v1/uaucReport/remarkReadNotification")]
        [SwaggerOperation("Remark Read Notification")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If Notification was not remarked")]
        public async Task<IHttpActionResult> RemarkReadNotification([FromBody] List<RemarkReadNotificationViewModel> notificationHandle)
        {
            var listWorkFlowHistoryId = new List<Guid>();
            var listIsRemarkReadNotification = new List<bool?>();

            foreach (var not in notificationHandle)
            {
                listWorkFlowHistoryId.Add(not.WorkFlowHistoryId);
                listIsRemarkReadNotification.Add(not.IsRemarkReadNotification);
            }

            var remarkReadNotificationCommand = new RemarkReadNotificationCommand();

            remarkReadNotificationCommand.WorkFlowHistoryIds = listWorkFlowHistoryId;
            remarkReadNotificationCommand.IsRemarkReadNotifications = listIsRemarkReadNotification;
            var uaucReport = await _uaucReportService.RemarkReadNotificationAsync(remarkReadNotificationCommand);

            return Ok(uaucReport);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/uaucReport/Export")]
        [SwaggerOperation("ExportUAUCReport")]
        public async Task<HttpResponseMessage> ExportUAUCReport([FromBody] UAUCReportSearchCommand filter)
        {
            var exportUaucReportResult = await _uaucReportService.ExportAsync(filter);
            var result = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StreamContent(exportUaucReportResult.FileStream)
            };
            result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = exportUaucReportResult.FileName };
            result.Content.Headers.ContentType = new MediaTypeHeaderValue(MimeTypeConstants.SpreadSheet);

            return result;
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/uaucReport/CheckEnableSwaCategory")]
        [SwaggerOperation("CheckEnableSwaCategory")]
        [SwaggerResponse(200, type: typeof(CheckEnableSwaCategoryCommand))]
        public async Task<IHttpActionResult> CheckEnableSwaCategory()
        {
            var cmd = new CheckEnableSwaCategoryCommand();

            var isenable = await _uaucReportService.CheckEnableSwaCategory(cmd);

            return Ok(isenable);
        }

        [HttpGet]
        [Route("v1/uaucReport/GetLastsubmittedDepartment")]
        [SwaggerOperation("GetLastsubmittedDepartment")]
        [SwaggerResponse(200, type: typeof(LastSubmittedDepartmentViewModel))]
        public async Task<IHttpActionResult> GetLastsubmittedDepartment([FromUri] GetLastSubmittedDepartmentCommand request)
        {
            if (request == null)
                request = new GetLastSubmittedDepartmentCommand();

            var result = await _uaucReportService.GetLastSubmittedDepartment(request);
            return Ok(result);
        }

        [HttpGet]
        [Route("v1/uaucReport/GetUserOracleCompany")]
        [SwaggerOperation("GetUserOracleCompany")]
        [SwaggerResponse(200, type: typeof(UserOracleCompanyViewModel))]
        public async Task<IHttpActionResult> GetUserOracleCompany([FromUri] GetUserOracleCompanyCommand request)
        {
            if (request == null)
                request = new GetUserOracleCompanyCommand();

            var result = await _uaucReportService.GetUserOracleCompany(request);
            return Ok(result);
        }

        [HttpGet]
        [Route("v1/uaucReport/get-workflow-information")]
        [SwaggerOperation("GetWorkflowInformation")]
        [SwaggerResponse(200, type: typeof(UaucReportViewModel))]
        public async Task<IHttpActionResult> GetWorkflowInformation(Guid id)
        {
            var result = await _uaucReportService.GetWorkflowInformation(new GetWorkflowInformationCommand() { Id = id });
            return Ok(result);
        }

        [HttpGet]
        [Route("v1/uaucReport/observation-date")]
        [SwaggerOperation("GetWorkflowInformation")]
        [SwaggerResponse(200, type: typeof(UaucReportViewModel))]
        public async Task<IHttpActionResult> GetObservationDate(Guid id)
        {
            var result = await _uaucReportService.GetObservationDate(new GetByIdCommand { Id = id });
            return Ok(result);
        }
    }
}
