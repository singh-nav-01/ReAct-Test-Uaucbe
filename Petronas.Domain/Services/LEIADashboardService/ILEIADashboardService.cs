using Petronas.Core.ViewModel;
using Petronas.Domain.Commands;
using Petronas.Domain.Models.Leia;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface ILEIADashboardService
    {
        Task<LeiaTrendingOnZetoViolationViewModel> GetLeiaTrendingOnZetoViolationAsync(GetLeiaTrendingOnZetoViolationCommand request);
        Task<LeiaTrendingOnZetoViolationLineChartViewModel> GetLeiaTrendingOnZetoViolationLineChartAsync(GetLeiaTrendingOnZetoViolationLineChartCommand request);
        Task<LeiaHighlightRiskActivityViewModel> GetLeiaHighlightRiskActivityAsync(GetLeiaHighlightRiskActivityCommand request);
        Task<LeiaHighlightRiskActivityLineChartViewModel> GetLeiaHighlightRiskActivityLineChartAsync(GetLeiaHighlightRiskActivityLineChartCommand request);
        Task<LeiaPotentialIncidentViewModel> GetLeiaPotentialIncidentAsync(GetLeiaPotentialIncidentCommand request);
        Task<LeiaPotentialIncidentLineChartViewModel> GetLeiaPotentialIncidentLineChartAsync(GetLeiaPotentialIncidentLineChartCommand request);
        Task<LeiaTrendingHighlightOfIncidentViewModel> GetLeiaTrendingHighlightOfIncidentAsync(GetLeiaTrendingHighlightOfIncidentCommand request);
        Task<LeiaReportSubmissionAnalysisViewModel> GetLeiaReportSubmissionAnalysisAsync(GetLeiaReportSubmissionAnalysisCommand request);
        Task<LeiaReportSubmissionAnalysisLineChartViewModel> GetLeiaReportSubmissionAnalysisLineChartAsync(GetLeiaReportSubmissionAnalysisLineChartCommand request);
        Task<AppResult<LeiaReportModel>> GetLeiaData(LeiaDashboardBaseCommand request);
    }
}
