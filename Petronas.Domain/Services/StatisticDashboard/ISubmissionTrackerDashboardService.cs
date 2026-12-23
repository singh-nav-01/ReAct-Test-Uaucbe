using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.StatisticDashboard;
using Petronas.Domain.ViewModel.StatisticDashboard;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.StatisticDashboard
{
    public interface ISubmissionTrackerDashboardService
    {
        Task<SubmisstionByIndividualsViewModel> GetSubmisstionByIndividualsAsync(GetSubmisstionByIndividualsCommand request);
        Task<SubmisstionByWeekViewModel> GetSubmisstionByWeekAsync(GetSubmisstionByWeekCommand command);
        Task<List<OverallSubmissionViewModel>> GetOverallSubmissionAsync(GetOverallSubmissionCommand command);
        Task<ExportExcelSubmissionByIndividualsViewModel> ExportExcelSubmissionByIndividualsAsync(ExportExcelSubmissionByIndividualsCommand command);
        Task<ExportExcelOverallSubmissionViewModel> ExportExcelOverallSubmissionAsync(ExportExcelOverallSubmissionCommand command);
        Task<PaginatedResult<SubmisstionDetailByIndividualViewModel>> GetSubmisstionDetailByIndividualAsync(GetSubmisstionDetailByIndividualCommand request);
        Task<PaginatedResult<OverallSubmissionDetailViewModel>> GetOverallSubmissionDetailAsync(OverallSubmissionDetailCommand command);
        Task<ExportExcelSubmissionDetailByIndividualViewModel> ExportExcelSubmissionDetailByIndividualAsync(ExportExcelSubmissionDetailByIndividualCommand command);
        Task<ExportExcelOverallSubmissionDetailViewModel> ExportExcelOverallSubmissionDetailAsync(ExportExcelOverallSubmissionDetailCommand command);
    }
}