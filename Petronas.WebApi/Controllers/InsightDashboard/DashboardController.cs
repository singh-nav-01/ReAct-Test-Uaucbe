using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Services;
using Petronas.Domain.ViewModel;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;
using WebApi.OutputCache.V2;

namespace Petronas.WebApi.Controllers
{
    ///<Summary>
    /// 
    ///</Summary>
    [RoutePrefix("v1/Dashboard")]
    public class DashboardController : BaseController
    {
        private readonly IInsightDashboardService _insightDashboardService;

        ///<Summary>
        /// 
        ///</Summary>
        public DashboardController(IInsightDashboardService insightDashboardService)
        {
            _insightDashboardService = insightDashboardService;
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetLastUpdated")]
        [SwaggerOperation("GetLastUpdated")]
        [SwaggerResponse(200, type: typeof(DateTime))]
        public async Task<IHttpActionResult> GetLastUpdatedAsync([FromUri] GetLastUpdatedCommand request)
        {
            if (request == null) request = new GetLastUpdatedCommand();

            var result = await _insightDashboardService.GetLastUdatedAsync(request);

            return Ok(result);
        }

        /////<Summary>
        ///// 
        /////</Summary>
        //[HttpGet]
        //[Route("ExistOrganizationTree")]
        //[SwaggerOperation("ExistOrganizationTree")]
        //[SwaggerResponse(200, type: typeof(bool))]
        //public async Task<IHttpActionResult> ExistOrganizationTreeAsync()
        //{
        //    return Ok(MemoryCache.Default.Get(Constant.EnumerationName.OrganizationTree) != null);
        //}

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetOrganizationTree")]
        //[CompressFilter]
        [SwaggerOperation("GetOrganizationTree")]
        [SwaggerResponse(200, type: typeof(DashboardTreeNodeViewModel))]
        public async Task<IHttpActionResult> GetOrganizationTreeAsync()
        {
            var cmd = new GetOrganizationTreeCommand();

            var result = await _insightDashboardService.GetOrganizationTreeWithFavoriteAsync(cmd);
            if (result == null)
                return NotFound("LOCATION_NOT_FOUND");

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetTotalUAUC")]
        [SwaggerOperation("GetTotalUAUC")]
        [SwaggerResponse(200, type: typeof(TotalUAUCViewModel))]
        public async Task<IHttpActionResult> GetTotalUAUCAsync([FromUri] GetTotalUAUCCommand request)
        {
            if (request == null) request = new GetTotalUAUCCommand();

            var result = await _insightDashboardService.GetTotalUAUCAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetUAUCByLevel")]
        [SwaggerOperation("GetUAUCByLevel")]
        [SwaggerResponse(200, type: typeof(UAUCByLevelViewModel))]
        public async Task<IHttpActionResult> GetUAUCByLevelAsync([FromUri] GetUAUCByLevelCommand request)
        {
            if (request == null) request = new GetUAUCByLevelCommand();

            var result = await _insightDashboardService.GetUAUCByLevelAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetPotentialIncident")]
        [SwaggerOperation("GetPotentialIncident")]
        [SwaggerResponse(200, type: typeof(PotentialIncidentViewModel))]
        public async Task<IHttpActionResult> GetPotentialIncidentAsync([FromUri] GetPotentialIncidentCommand request)
        {
            if (request == null) request = new GetPotentialIncidentCommand();

            var result = await _insightDashboardService.GetPotentialIncidentAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetPotentialIncidentsByLevel")]
        [SwaggerOperation("GetPotentialIncidentsByLevel")]
        [SwaggerResponse(200, type: typeof(List<List<PotentialIncidentByLevelViewModel>>))]
        public async Task<IHttpActionResult> GetPotentialIncidentsByLevelAsync([FromUri] GetPotentialIncidentByLevelCommand request)
        {
            if (request == null) request = new GetPotentialIncidentByLevelCommand();

            var result = await _insightDashboardService.GetPotentialIncidentsByLevelAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetHazard")]
        [SwaggerOperation("GetHazard")]
        [SwaggerResponse(200, type: typeof(HazardViewModel))]
        public async Task<IHttpActionResult> GetHazardAsync([FromUri] GetHazardCommand request)
        {
            if (request == null) request = new GetHazardCommand();

            var result = await _insightDashboardService.GetHazardAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Issues in Safe Observation
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetIssuesInSafeObservation")]
        [SwaggerOperation("GetIssuesInSafeObservation")]
        [SwaggerResponse(200, type: typeof(HazardViewModel))]
        public async Task<IHttpActionResult> GetIssuesInSafeObservationAsync([FromUri] GetIssuesInSafeObservationCommand request)
        {
            if (request == null) request = new GetIssuesInSafeObservationCommand();

            var result = await _insightDashboardService.GetIssuesInSafeObservationAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetStopWorkAuthorities")]
        [SwaggerOperation("GetStopWorkAuthorities")]
        [SwaggerResponse(200, type: typeof(StopWorkAuthoritiesViewModel))]
        public async Task<IHttpActionResult> GetStopWorkAuthoritiesAsync([FromUri] GetStopWorkAuthoritiesCommand request)
        {
            if (request == null) request = new GetStopWorkAuthoritiesCommand();

            var result = await _insightDashboardService.GetStopWorkAuthoritiesAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetNearRepeatInReportedUAUC")]
        [SwaggerOperation("GetNearRepeatInReportedUAUC")]
        [SwaggerResponse(200, type: typeof(NearRepeatInReportedUAUCViewModel[]))]
        public async Task<IHttpActionResult> GetNearRepeatInReportedUAUCAsync([FromUri] GetNearRepeatInReportedUAUCCommand request)
        {
            if (request == null) request = new GetNearRepeatInReportedUAUCCommand();

            var result = await _insightDashboardService.GetNearRepeatInReportedUAUCAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetQualityChecking")]
        [SwaggerOperation("GetQualityChecking")]
        [SwaggerResponse(200, type: typeof(List<QualityCheckingViewModel>))]
        public async Task<IHttpActionResult> GetQualityCheckingAsync([FromUri] GetQualityCheckingCommand request)
        {
            if (request == null) request = new GetQualityCheckingCommand();

            var result = await _insightDashboardService.GetQualityCheckingAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetPotentialZetoViolations")]
        [SwaggerOperation("GetPotentialZetoViolations")]
        [SwaggerResponse(200, type: typeof(PotentialZetoViolationsViewModel))]
        public async Task<IHttpActionResult> GetPotentialZetoViolationsAsync([FromUri] GetPotentialZetoViolationsCommand request)
        {
            if (request == null) request = new GetPotentialZetoViolationsCommand();

            var result = await _insightDashboardService.GetPotentialZetoViolationsAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetPendingForEndorsementByPotentialIncident")]
        [SwaggerOperation("GetPendingForEndorsementByPotentialIncident")]
        [SwaggerResponse(200, type: typeof(PendingForEndorsementByPotentialIncidentViewModel))]
        public async Task<IHttpActionResult> GetPendingForEndorsementByPotentialIncidentAsync([FromUri] GetPendingForEndorsementByPotentialIncidentCommand request)
        {
            if (request == null) request = new GetPendingForEndorsementByPotentialIncidentCommand();

            var result = await _insightDashboardService.GetPendingForEndorsementByPotentialIncidentAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("GetIncidentsInPast6Months")]
        [SwaggerOperation("GetIncidentsInPast6Months")]
        [SwaggerResponse(200, type: typeof(PaginatedResult<IncidentsInPast6MonthsViewModel>))]
        public async Task<IHttpActionResult> GetIncidentsInPast6MonthsAsync([FromBody] GetIncidentsInPast6MonthsCommand request)
        {
            if (request == null) request = new GetIncidentsInPast6MonthsCommand();

            var result = await _insightDashboardService.GetIncidentsInPast6MonthsAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Get Near Miss
        /// </summary>
        [HttpGet]
        [Route("GetNearMiss")]
        [SwaggerOperation("GetNearMiss")]
        [SwaggerResponse(200, type: typeof(NearMissViewModel))]
        public async Task<IHttpActionResult> GetNearMissAsync([FromUri] GetNearMissCommand request)
        {
            if (request == null) request = new GetNearMissCommand();

            var result = await _insightDashboardService.GetNearMissAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// Get Rejected Unsafe Condition - Pie Chart
        ///</Summary>
        [HttpGet]
        [Route("GetRejectedUnsafeCondition")]
        [SwaggerOperation("GetRejectedUnsafeCondition")]
        [SwaggerResponse(200, type: typeof(RejectedUnsafeConditionViewModel[]))]
        public async Task<IHttpActionResult> GetRejectedUnsafeConditionAsync([FromUri] GetRejectedUnsafeConditionCommand request)
        {
            if (request == null) request = new GetRejectedUnsafeConditionCommand();

            var result = await _insightDashboardService.GetRejectedUnsafeConditionAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// Get Top Activities in Reported UAUC
        ///</Summary>
        [HttpGet]
        [Route("GetTopActivities")]
        [SwaggerOperation("GetTopActivities")]
        [SwaggerResponse(200, type: typeof(TopActivitiesViewModel))]
        public async Task<IHttpActionResult> GetTopActivitiesAsync([FromUri] GetTopActivitiesCommand request)
        {
            if (request == null) request = new GetTopActivitiesCommand();

            var result = await _insightDashboardService.GetTopActivitiesAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Get Rate of Closure
        /// </summary>
        [HttpGet]
        [Route("GetRateOfClosure")]
        [SwaggerOperation("GetRateOfClosure")]
        [SwaggerResponse(200, type: typeof(RateOfClosureViewModel))]
        public async Task<IHttpActionResult> GetRateOfClosureAsync([FromUri] GetRateOfClosureCommand request)
        {
            if (request == null) request = new GetRateOfClosureCommand();

            var result = await _insightDashboardService.GetRateOfClosureAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }
    }
}
