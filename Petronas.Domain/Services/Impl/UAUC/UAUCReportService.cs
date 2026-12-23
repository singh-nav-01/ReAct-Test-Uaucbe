using Petronas.Core.Command;
using Petronas.Core.ViewModel;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.AFWE;
using Petronas.Domain.Commands.AISC;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Services.UAUC;
using Petronas.Domain.ViewModel;
using Petronas.Domain.ViewModel.UAUC;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.UAUC
{
    public class UaucReportService : BaseService, IUaucReportService
    {
        public UaucReportService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<PaginatedResult<UaucReportViewModel>> SearchAsync(UAUCReportSearchCommand request)
        {
            return commandProcessor.ProcessAsync<UAUCReportSearchCommand, PaginatedResult<UaucReportViewModel>>(request);
        }

        public Task<ExportUaucReportStreamViewModel> ExportAsync(UAUCReportSearchCommand request)
        {
            return commandProcessor.ProcessAsync<UAUCReportSearchCommand, ExportUaucReportStreamViewModel>(request);
        }

        public Task<bool> CreateAsync(UAUCReportCreateCommand request)
        {
            return commandProcessor.ProcessAsync<UAUCReportCreateCommand, bool>(request);
        }

        public Task<bool> UpdateAsync(UAUCReportUpdateCommand request)
        {
            return commandProcessor.ProcessAsync<UAUCReportUpdateCommand, bool>(request);
        }

        public Task<bool> DeleteAsync(UAUCReportDeleteByIdCommand request)
        {
            return commandProcessor.ProcessAsync<UAUCReportDeleteByIdCommand, bool>(request);
        }

        public Task<bool> RevertAsync(UAUCReportRevertCommand request)
        {
            return commandProcessor.ProcessAsync<UAUCReportRevertCommand, bool>(request);
        }

        public Task<bool> RejectAsync(UAUCReportRejectCommand request)
        {
            return commandProcessor.ProcessAsync<UAUCReportRejectCommand, bool>(request);
        }

        public Task<bool> EndorseAsync(UAUCReportEndorseCommand request)
        {
            return commandProcessor.ProcessAsync<UAUCReportEndorseCommand, bool>(request);
        }

        public Task<bool> ForwardAsync(UAUCReportForwardCommand request)
        {
            return commandProcessor.ProcessAsync<UAUCReportForwardCommand, bool>(request);
        }

        public Task<bool> ConfirmAsync(UAUCReportConfirmCommand request)
        {
            return commandProcessor.ProcessAsync<UAUCReportConfirmCommand, bool>(request);
        }

        public Task<bool> CloseAsync(UAUCReportCloseCommand request)
        {
            return commandProcessor.ProcessAsync<UAUCReportCloseCommand, bool>(request);
        }
        public Task<bool> CancelAsync(UAUCReportCancelCommand request)
        {
            return commandProcessor.ProcessAsync<UAUCReportCancelCommand, bool>(request);
        }
        public Task<bool> EndorseInSearchAsync(EndorseInSearchCommand request)
        {
            return commandProcessor.ProcessAsync<EndorseInSearchCommand, bool>(request);
        }

        public Task<UaucReportViewModel> GetAsync(GetByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, UaucReportViewModel>(request);
        }

        public Task<List<WorkflowHistoryTrackingModel>> GetUAUCReportMultipleWorkflowHistoryTrackingModelAsync(GetUAUCReportMultipleWorkflowHistoryTrackingModelCommand request)
        {
            return commandProcessor.ProcessAsync<GetUAUCReportMultipleWorkflowHistoryTrackingModelCommand, List<WorkflowHistoryTrackingModel>>(request);
        }

        public Task<List<WorkflowWorkflowTrackingModel>> GetUAUCReportMultipleWorkflowWorkflowTrackingModelAsync(GetUAUCReportMultipleWorkflowWorkflowTrackingModelCommand request)
        {
            return commandProcessor.ProcessAsync<GetUAUCReportMultipleWorkflowWorkflowTrackingModelCommand, List<WorkflowWorkflowTrackingModel>>(request);
        }

        public Task<bool> CheckAllFindingActionItemClose(CheckAllFindingActionItemCloseCommand request)
        {
            return commandProcessor.ProcessAsync<CheckAllFindingActionItemCloseCommand, bool>(request);
        }

        public Task<PaginatedResult<UaucReportViewNotificationModel>> NotificationhAsync(NotificationListingCommand request)
        {
            return commandProcessor.ProcessAsync<NotificationListingCommand, PaginatedResult<UaucReportViewNotificationModel>>(request);
        }

        public Task<bool> DeleteNotificationAsync(DeleteNotificationCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteNotificationCommand, bool>(request);
        }

        public Task<bool> RemarkReadNotificationAsync(RemarkReadNotificationCommand request)
        {
            return commandProcessor.ProcessAsync<RemarkReadNotificationCommand, bool>(request);
        }

        public Task<bool> CheckEnableSwaCategory(CheckEnableSwaCategoryCommand request)
        {
            return commandProcessor.ProcessAsync<CheckEnableSwaCategoryCommand, bool>(request);
        }

        public Task<LastSubmittedDepartmentViewModel> GetLastSubmittedDepartment(GetLastSubmittedDepartmentCommand request)
        {
            return commandProcessor.ProcessAsync<GetLastSubmittedDepartmentCommand, LastSubmittedDepartmentViewModel>(request);
        }

        public Task<UserOracleCompanyViewModel> GetUserOracleCompany(GetUserOracleCompanyCommand request)
        {
            return commandProcessor.ProcessAsync<GetUserOracleCompanyCommand, UserOracleCompanyViewModel>(request);
        }

        public Task<AppResult<Guid>> AiscUaucCreateAsync(AiscUaucCreateCommand command)
        {
            return commandProcessor.ProcessAsync<AiscUaucCreateCommand, AppResult<Guid>>(command);
        }

        public Task<AppResult<Guid>> AfweUaucCreateAsync(AfweUaucCreateCommand command)
        {
            return commandProcessor.ProcessAsync<AfweUaucCreateCommand, AppResult<Guid>>(command);
        }

        public Task<UaucReportViewModel> GetWorkflowInformation(GetWorkflowInformationCommand command)
        {
            return commandProcessor.ProcessAsync<GetWorkflowInformationCommand, UaucReportViewModel>(command);
        }

        public Task<DateTime?> GetObservationDate(GetByIdCommand command)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, DateTime?>(command);
        }
    }
}
