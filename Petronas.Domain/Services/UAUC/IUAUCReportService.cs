using Petronas.Core.ViewModel;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.AFWE;
using Petronas.Domain.Commands.AISC;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.ViewModel;
using Petronas.Domain.ViewModel.UAUC;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.UAUC
{
    public interface IUaucReportService
    {
        Task<UaucReportViewModel> GetAsync(GetByIdCommand request);
        Task<PaginatedResult<UaucReportViewModel>> SearchAsync(UAUCReportSearchCommand request);
        Task<ExportUaucReportStreamViewModel> ExportAsync(UAUCReportSearchCommand request);

        Task<bool> CreateAsync(UAUCReportCreateCommand request);
        Task<bool> UpdateAsync(UAUCReportUpdateCommand request);
        Task<bool> DeleteAsync(UAUCReportDeleteByIdCommand request);
        Task<List<WorkflowHistoryTrackingModel>> GetUAUCReportMultipleWorkflowHistoryTrackingModelAsync(GetUAUCReportMultipleWorkflowHistoryTrackingModelCommand request);
        Task<List<WorkflowWorkflowTrackingModel>> GetUAUCReportMultipleWorkflowWorkflowTrackingModelAsync(GetUAUCReportMultipleWorkflowWorkflowTrackingModelCommand request);
        Task<bool> RevertAsync(UAUCReportRevertCommand request);
        Task<bool> RejectAsync(UAUCReportRejectCommand request);
        Task<bool> EndorseAsync(UAUCReportEndorseCommand request);
        Task<bool> ForwardAsync(UAUCReportForwardCommand request);
        Task<bool> ConfirmAsync(UAUCReportConfirmCommand request);
        Task<bool> CloseAsync(UAUCReportCloseCommand request);
        Task<bool> EndorseInSearchAsync(EndorseInSearchCommand request);
        Task<bool> CheckAllFindingActionItemClose(CheckAllFindingActionItemCloseCommand request);
        Task<PaginatedResult<UaucReportViewNotificationModel>> NotificationhAsync(NotificationListingCommand request);

        Task<bool> DeleteNotificationAsync(DeleteNotificationCommand request);

        Task<bool> RemarkReadNotificationAsync(RemarkReadNotificationCommand request);

        Task<bool> CheckEnableSwaCategory(CheckEnableSwaCategoryCommand request);
        Task<LastSubmittedDepartmentViewModel> GetLastSubmittedDepartment(GetLastSubmittedDepartmentCommand request);
        Task<UserOracleCompanyViewModel> GetUserOracleCompany(GetUserOracleCompanyCommand request);
        Task<AppResult<Guid>> AiscUaucCreateAsync(AiscUaucCreateCommand command);
        Task<UaucReportViewModel> GetWorkflowInformation(GetWorkflowInformationCommand command);
        Task<DateTime?> GetObservationDate(GetByIdCommand command);
        Task<bool> CancelAsync(UAUCReportCancelCommand request);
        Task<AppResult<Guid>> AfweUaucCreateAsync(AfweUaucCreateCommand command);
    }
}
