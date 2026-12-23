using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using Petronas.Domain.ViewModel.InsightDashboard.Favorite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl
{
    public class InsightDashboardtService : BaseService, IInsightDashboardService
    {
        public InsightDashboardtService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<DateTime> GetLastUdatedAsync(GetLastUpdatedCommand request)
        {
            return commandProcessor.ProcessAsync<GetLastUpdatedCommand, DateTime>(request);
        }

        public Task<DashboardTreeNodeViewModel> GetOrganizationTreeAsync(GetOrganizationTreeCommand request)
        {
            return commandProcessor.ProcessAsync<GetOrganizationTreeCommand, DashboardTreeNodeViewModel>(request);
        }

        public Task<DashboardTreeNodeWithFavoriteViewModel> GetOrganizationTreeWithFavoriteAsync(GetOrganizationTreeCommand request)
        {
            return commandProcessor.ProcessAsync<GetOrganizationTreeCommand, DashboardTreeNodeWithFavoriteViewModel>(request);
        }

        public Task<TotalUAUCViewModel> GetTotalUAUCAsync(GetTotalUAUCCommand request)
        {
            return commandProcessor.ProcessAsync<GetTotalUAUCCommand, TotalUAUCViewModel>(request);
        }

        public Task<List<PotentialIncidentViewModel>> GetPotentialIncidentAsync(GetPotentialIncidentCommand request)
        {
            return commandProcessor.ProcessAsync<GetPotentialIncidentCommand, List<PotentialIncidentViewModel>>(request);
        }

        public Task<UAUCByLevelViewModel> GetUAUCByLevelAsync(GetUAUCByLevelCommand request)
        {
            return commandProcessor.ProcessAsync<GetUAUCByLevelCommand, UAUCByLevelViewModel>(request);
        }

        public Task<List<List<PotentialIncidentByLevelViewModel>>> GetPotentialIncidentsByLevelAsync(GetPotentialIncidentByLevelCommand request)
        {
            return commandProcessor.ProcessAsync<GetPotentialIncidentByLevelCommand, List<List<PotentialIncidentByLevelViewModel>>>(request);
        }

        public Task<HazardViewModel> GetHazardAsync(GetHazardCommand request)
        {
            return commandProcessor.ProcessAsync<GetHazardCommand, HazardViewModel>(request);
        }

        public Task<IssuesInSafeObservationViewModel> GetIssuesInSafeObservationAsync(GetIssuesInSafeObservationCommand request)
        {
            return commandProcessor.ProcessAsync<GetIssuesInSafeObservationCommand, IssuesInSafeObservationViewModel>(request);
        }

        public Task<StopWorkAuthoritiesViewModel> GetStopWorkAuthoritiesAsync(GetStopWorkAuthoritiesCommand request)
        {
            return commandProcessor.ProcessAsync<GetStopWorkAuthoritiesCommand, StopWorkAuthoritiesViewModel>(request);
        }

        public Task<NearRepeatInReportedUAUCViewModel> GetNearRepeatInReportedUAUCAsync(GetNearRepeatInReportedUAUCCommand request)
        {
            return commandProcessor.ProcessAsync<GetNearRepeatInReportedUAUCCommand, NearRepeatInReportedUAUCViewModel>(request);
        }

        public Task<List<QualityCheckingViewModel>> GetQualityCheckingAsync(GetQualityCheckingCommand request)
        {
            return commandProcessor.ProcessAsync<GetQualityCheckingCommand, List<QualityCheckingViewModel>>(request);
        }

        public Task<PotentialZetoViolationsViewModel> GetPotentialZetoViolationsAsync(GetPotentialZetoViolationsCommand request)
        {
            return commandProcessor.ProcessAsync<GetPotentialZetoViolationsCommand, PotentialZetoViolationsViewModel>(request);
        }

        public Task<PendingForEndorsementByPotentialIncidentViewModel> GetPendingForEndorsementByPotentialIncidentAsync(GetPendingForEndorsementByPotentialIncidentCommand request)
        {
            return commandProcessor.ProcessAsync<GetPendingForEndorsementByPotentialIncidentCommand, PendingForEndorsementByPotentialIncidentViewModel>(request);
        }

        public Task<PaginatedResult<IncidentsInPast6MonthsViewModel>> GetIncidentsInPast6MonthsAsync(GetIncidentsInPast6MonthsCommand request)
        {
            return commandProcessor.ProcessAsync<GetIncidentsInPast6MonthsCommand, PaginatedResult<IncidentsInPast6MonthsViewModel>>(request);
        }

        public Task<NearMissViewModel> GetNearMissAsync(GetNearMissCommand request)
        {
            return commandProcessor.ProcessAsync<GetNearMissCommand, NearMissViewModel>(request);
        }

        public Task<RejectedUnsafeConditionViewModel> GetRejectedUnsafeConditionAsync(GetRejectedUnsafeConditionCommand request)
        {
            return commandProcessor.ProcessAsync<GetRejectedUnsafeConditionCommand, RejectedUnsafeConditionViewModel>(request);
        }

        public Task<TopActivitiesViewModel> GetTopActivitiesAsync(GetTopActivitiesCommand request)
        {
            return commandProcessor.ProcessAsync<GetTopActivitiesCommand, TopActivitiesViewModel>(request);
        }

        public Task<RateOfClosureStackChartViewModel> GetRateOfClosureAsync(GetRateOfClosureCommand request)
        {
            return commandProcessor.ProcessAsync<GetRateOfClosureCommand, RateOfClosureStackChartViewModel>(request);
        }

    }
}
