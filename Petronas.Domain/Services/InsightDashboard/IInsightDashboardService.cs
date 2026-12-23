using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using Petronas.Domain.ViewModel.InsightDashboard.Favorite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface IInsightDashboardService
    {
        Task<DateTime> GetLastUdatedAsync(GetLastUpdatedCommand request);
        Task<DashboardTreeNodeViewModel> GetOrganizationTreeAsync(GetOrganizationTreeCommand request);
        Task<DashboardTreeNodeWithFavoriteViewModel> GetOrganizationTreeWithFavoriteAsync(GetOrganizationTreeCommand request);
        Task<TotalUAUCViewModel> GetTotalUAUCAsync(GetTotalUAUCCommand request);
        Task<List<PotentialIncidentViewModel>> GetPotentialIncidentAsync(GetPotentialIncidentCommand request);
        Task<UAUCByLevelViewModel> GetUAUCByLevelAsync(GetUAUCByLevelCommand request);
        Task<List<List<PotentialIncidentByLevelViewModel>>> GetPotentialIncidentsByLevelAsync(GetPotentialIncidentByLevelCommand request);
        Task<HazardViewModel> GetHazardAsync(GetHazardCommand request);
        Task<IssuesInSafeObservationViewModel> GetIssuesInSafeObservationAsync(GetIssuesInSafeObservationCommand request);
        Task<StopWorkAuthoritiesViewModel> GetStopWorkAuthoritiesAsync(GetStopWorkAuthoritiesCommand request);
        Task<NearRepeatInReportedUAUCViewModel> GetNearRepeatInReportedUAUCAsync(GetNearRepeatInReportedUAUCCommand request);
        Task<List<QualityCheckingViewModel>> GetQualityCheckingAsync(GetQualityCheckingCommand request);
        Task<PotentialZetoViolationsViewModel> GetPotentialZetoViolationsAsync(GetPotentialZetoViolationsCommand request);
        Task<PendingForEndorsementByPotentialIncidentViewModel> GetPendingForEndorsementByPotentialIncidentAsync(GetPendingForEndorsementByPotentialIncidentCommand request);
        Task<PaginatedResult<IncidentsInPast6MonthsViewModel>> GetIncidentsInPast6MonthsAsync(GetIncidentsInPast6MonthsCommand request);
        Task<NearMissViewModel> GetNearMissAsync(GetNearMissCommand request);

        Task<RejectedUnsafeConditionViewModel> GetRejectedUnsafeConditionAsync(GetRejectedUnsafeConditionCommand request);
        Task<TopActivitiesViewModel> GetTopActivitiesAsync(GetTopActivitiesCommand request);
        Task<RateOfClosureStackChartViewModel> GetRateOfClosureAsync(GetRateOfClosureCommand request);
    }
}
