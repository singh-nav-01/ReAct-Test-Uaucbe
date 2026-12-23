using Petronas.Core.ViewModel;
using Petronas.Domain.Commands;
using Petronas.Domain.Models.Leia;
using Petronas.Domain.Services;
using Petronas.Domain.ViewModel;
using Petronas.WebApi.Filters;
using Swashbuckle.Swagger.Annotations;
using Petronas.WebApi.Filters;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers
{
    [RoutePrefix("v1/LEIADashboard")]
    public class LEIADashboardController : BaseController
    {
        private readonly ILEIADashboardService _leiaDashboardService;

        public LEIADashboardController(ILEIADashboardService leiaDashboardService)
        {
            _leiaDashboardService = leiaDashboardService;
        }

        [HttpGet]
        [Route("GetLeiaTrendingOnZetoViolation")]
        [SwaggerOperation("GetLeiaTrendingOnZetoViolation")]
        [SwaggerResponse(200, type: typeof(LeiaTrendingOnZetoViolationViewModel))]
        public async Task<IHttpActionResult> GetTrendingOnZetoViolation([FromUri] GetLeiaTrendingOnZetoViolationCommand request)
        {
            if (request == null) request = new GetLeiaTrendingOnZetoViolationCommand();

            var result = await _leiaDashboardService.GetLeiaTrendingOnZetoViolationAsync(request);

            return Ok(result);
        }

        [HttpGet]
        [Route("GetLeiaTrendingOnZetoViolationLineChart")]
        [SwaggerOperation("GetLeiaTrendingOnZetoViolationLineChart")]
        [SwaggerResponse(200, type: typeof(LeiaTrendingOnZetoViolationLineChartViewModel))]
        public async Task<IHttpActionResult> GetTrendingOnZetoViolationLineChart([FromUri] GetLeiaTrendingOnZetoViolationLineChartCommand request)
        {
            if (request == null) request = new GetLeiaTrendingOnZetoViolationLineChartCommand();

            var result = await _leiaDashboardService.GetLeiaTrendingOnZetoViolationLineChartAsync(request);

            return Ok(result);
        }

        [HttpGet]
        [Route("GetLeiaHighlightRiskActivity")]
        [SwaggerOperation("GetLeiaHighlightRiskActivity")]
        [SwaggerResponse(200, type: typeof(LeiaHighlightRiskActivityViewModel))]
        public async Task<IHttpActionResult> GetHighlightRiskActivity([FromUri] GetLeiaHighlightRiskActivityCommand request)
        {
            if (request == null) request = new GetLeiaHighlightRiskActivityCommand();

            var result = await _leiaDashboardService.GetLeiaHighlightRiskActivityAsync(request);

            return Ok(result);
        }

        [HttpGet]
        [Route("GetLeiaHighlightRiskActivityLineChart")]
        [SwaggerOperation("GetLeiaHighlightRiskActivityLineChart")]
        [SwaggerResponse(200, type: typeof(LeiaHighlightRiskActivityLineChartViewModel))]
        public async Task<IHttpActionResult> GetHighlightRiskActivityLineChart([FromUri] GetLeiaHighlightRiskActivityLineChartCommand request)
        {
            if (request == null) request = new GetLeiaHighlightRiskActivityLineChartCommand();

            var result = await _leiaDashboardService.GetLeiaHighlightRiskActivityLineChartAsync(request);

            return Ok(result);
        }

        [HttpGet]
        [Route("GetLeiaPotentialIncident")]
        [SwaggerOperation("GetLeiaPotentialIncident")]
        [SwaggerResponse(200, type: typeof(LeiaPotentialIncidentViewModel))]
        public async Task<IHttpActionResult> GetPotentialIncident([FromUri] GetLeiaPotentialIncidentCommand request)
        {
            if (request == null) request = new GetLeiaPotentialIncidentCommand();

            var result = await _leiaDashboardService.GetLeiaPotentialIncidentAsync(request);

            return Ok(result);
        }

        [HttpGet]
        [Route("GetLeiaPotentialIncidentLineChart")]
        [SwaggerOperation("GetLeiaPotentialIncidentLineChart")]
        [SwaggerResponse(200, type: typeof(LeiaPotentialIncidentLineChartViewModel))]
        public async Task<IHttpActionResult> GetPotentialIncidentLineChart([FromUri] GetLeiaPotentialIncidentLineChartCommand request)
        {
            if (request == null) request = new GetLeiaPotentialIncidentLineChartCommand();

            var result = await _leiaDashboardService.GetLeiaPotentialIncidentLineChartAsync(request);

            return Ok(result);
        }

        [HttpGet]
        [Route("GetTrendingHighlightOfIncident")]
        [SwaggerOperation("GetTrendingHighlightOfIncident")]
        [SwaggerResponse(200, type: typeof(LeiaTrendingHighlightOfIncidentViewModel))]
        public async Task<IHttpActionResult> GetTrendingHighlightOfIncident([FromUri] GetLeiaTrendingHighlightOfIncidentCommand request)
        {
            if (request == null) request = new GetLeiaTrendingHighlightOfIncidentCommand();

            var result = await _leiaDashboardService.GetLeiaTrendingHighlightOfIncidentAsync(request);

            return Ok(result);
        }

        [HttpGet]
        [Route("GetReportSubmissionAnalysis")]
        [SwaggerOperation("GetReportSubmissionAnalysis")]
        [SwaggerResponse(200, type: typeof(LeiaReportSubmissionAnalysisViewModel))]
        public async Task<IHttpActionResult> GetReportSubmissionAnalysis([FromUri] GetLeiaReportSubmissionAnalysisCommand request)
        {
            if (request == null) request = new GetLeiaReportSubmissionAnalysisCommand();

            var result = await _leiaDashboardService.GetLeiaReportSubmissionAnalysisAsync(request);

            return Ok(result);
        }

        [HttpGet]
        [Route("GetReportSubmissionAnalysisLineChart")]
        [SwaggerOperation("GetReportSubmissionAnalysisLineChart")]
        [SwaggerResponse(200, type: typeof(LeiaReportSubmissionAnalysisLineChartViewModel))]
        public async Task<IHttpActionResult> GetReportSubmissionAnalysisLineChart([FromUri] GetLeiaReportSubmissionAnalysisLineChartCommand request)
        {
            if (request == null) request = new GetLeiaReportSubmissionAnalysisLineChartCommand();

            var result = await _leiaDashboardService.GetLeiaReportSubmissionAnalysisLineChartAsync(request);

            return Ok(result);
        }

        [HttpGet]
        [Route("get-leia-data")]
        [SwaggerOperation("get-leia-data")]
        [SwaggerResponse(200, type: typeof(LeiaReportModel))]
        [AllowAnonymous]
        [ApiKeyAuthorize]
        public async Task<IHttpActionResult> GetLeiaData([FromUri] LeiaDashboardBaseCommand request)
        {
            if (request == null) request = new LeiaDashboardBaseCommand();

            var result = await _leiaDashboardService.GetLeiaData(request);

            return Ok(result.Data);
        }

        [HttpGet]
        [Route("get-leia-data-aiira")]
        [SwaggerOperation("get-leia-data-aiira")]
        [SwaggerResponse(200, type: typeof(AppResult<LeiaReportModel>))]
        [AllowAnonymous]
        [ApiKeyAuthorize]
        public async Task<IHttpActionResult> GetLeiaDataAiira([FromUri] LeiaDashboardBaseCommand request)
        {
            if (request == null) request = new LeiaDashboardBaseCommand();

            var result = await _leiaDashboardService.GetLeiaData(request);

            return Ok(result);
        }
    }
}
