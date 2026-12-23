using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.StatisticDashboard;
using Petronas.Domain.Services.StatisticDashboard;
using Petronas.Domain.ViewModel.StatisticDashboard;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.StatisticDashboard
{
    public class SubmissionTrackerDashboardService : BaseService, ISubmissionTrackerDashboardService
    {
        public SubmissionTrackerDashboardService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<SubmisstionByIndividualsViewModel> GetSubmisstionByIndividualsAsync(GetSubmisstionByIndividualsCommand request)
        {
            return commandProcessor.ProcessAsync<GetSubmisstionByIndividualsCommand, SubmisstionByIndividualsViewModel>(request);
        }

        public Task<List<OverallSubmissionViewModel>> GetOverallSubmissionAsync(GetOverallSubmissionCommand request)
        {
            return commandProcessor.ProcessAsync<GetOverallSubmissionCommand, List<OverallSubmissionViewModel>>(request);
        }

        public Task<SubmisstionByWeekViewModel> GetSubmisstionByWeekAsync(GetSubmisstionByWeekCommand request)
        {
            return commandProcessor.ProcessAsync<GetSubmisstionByWeekCommand, SubmisstionByWeekViewModel>(request);
        }

        public Task<ExportExcelSubmissionByIndividualsViewModel> ExportExcelSubmissionByIndividualsAsync(ExportExcelSubmissionByIndividualsCommand request)
        {
            return commandProcessor.ProcessAsync<ExportExcelSubmissionByIndividualsCommand, ExportExcelSubmissionByIndividualsViewModel>(request);
        }

        public Task<ExportExcelOverallSubmissionViewModel> ExportExcelOverallSubmissionAsync(ExportExcelOverallSubmissionCommand request)
        {
            return commandProcessor.ProcessAsync<ExportExcelOverallSubmissionCommand, ExportExcelOverallSubmissionViewModel>(request);
        }

        public Task<PaginatedResult<SubmisstionDetailByIndividualViewModel>> GetSubmisstionDetailByIndividualAsync(GetSubmisstionDetailByIndividualCommand request)
        {
            return commandProcessor.ProcessAsync<GetSubmisstionDetailByIndividualCommand, PaginatedResult<SubmisstionDetailByIndividualViewModel>>(request);
        }

        public Task<PaginatedResult<OverallSubmissionDetailViewModel>> GetOverallSubmissionDetailAsync(OverallSubmissionDetailCommand request)
        {
            return commandProcessor.ProcessAsync<OverallSubmissionDetailCommand, PaginatedResult<OverallSubmissionDetailViewModel>>(request);
        }

        public Task<ExportExcelSubmissionDetailByIndividualViewModel> ExportExcelSubmissionDetailByIndividualAsync(ExportExcelSubmissionDetailByIndividualCommand request)
        {
            return commandProcessor.ProcessAsync<ExportExcelSubmissionDetailByIndividualCommand, ExportExcelSubmissionDetailByIndividualViewModel>(request);
        }

        public Task<ExportExcelOverallSubmissionDetailViewModel> ExportExcelOverallSubmissionDetailAsync(ExportExcelOverallSubmissionDetailCommand request)
        {
            return commandProcessor.ProcessAsync<ExportExcelOverallSubmissionDetailCommand, ExportExcelOverallSubmissionDetailViewModel>(request);
        }
    }
}
