using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Services.InsightDashboard;
using Petronas.Domain.ViewModel;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Petronas.WebApi.Controllers
{
    ///<Summary>
    /// 
    ///</Summary>
    [RoutePrefix("v1/Hazard")]
    public class HazardController : BaseController
    {
        private readonly IHazardService _hazardService;

        ///<Summary>
        /// 
        ///</Summary>
        public HazardController(IHazardService hazardService)
        {
            _hazardService = hazardService;
        }

        ///<Summary>
        /// 
        ///</Summary>
        ///
        [HttpGet]
        [Route("GetTab")]
        [SwaggerOperation("GetHazardTab")]
        [SwaggerResponse(200, type: typeof(List<HazardTabViewModel>))]
        public async Task<IHttpActionResult> GetTabAsync([FromUri] GetHazardTabCommand request)
        {
            if (request == null) request = new GetHazardTabCommand();

            var result = await _hazardService.GetTabAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetHazardByType")]
        [SwaggerOperation("GetHazardByType")]
        [SwaggerResponse(200, type: typeof(HazardByTypeViewModel))]
        public async Task<IHttpActionResult> GetHazardByTypeAsync([FromUri] GetHazardByTypeCommand request)
        {
            if (request == null) request = new GetHazardByTypeCommand();

            var result = await _hazardService.GetHazardByTypeAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchHazard")]
        [SwaggerResponse(200, type: typeof(PaginatedResult<HazardItemViewModel>))]
        public async Task<IHttpActionResult> SearchAsync([FromBody] SearchHazardCommand command)
        {
            var result = await _hazardService.SearchAsync(command);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Export Excel Hazard
        /// </summary>
        [HttpGet]
        [Route("ExportExcel")]
        [SwaggerOperation("exportExcel")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelAsync([FromUri] HazardExportExcelCommand command)
        {
            var exportModel = await _hazardService.ExportExcelAsync(command);
            if (exportModel == null || string.IsNullOrEmpty(exportModel.FileName) || exportModel.FileStream == null)
                throw new Exception("Not found");

            var result = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StreamContent(exportModel.FileStream)
            };

            result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = exportModel.FileName };
            result.Content.Headers.ContentType = new MediaTypeHeaderValue(MimeMapping.GetMimeMapping(exportModel.FileName));
            result.Content.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
            return result;
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetParentChecklistTab")]
        [SwaggerOperation("GetHazardParentChecklistTab")]
        [SwaggerResponse(200, type: typeof(List<HazardParentChecklistTab>))]
        public async Task<IHttpActionResult> GetHazardParentChecklistTabAsync([FromUri] GetHazardParentChecklistTabCommand request)
        {
            if (request == null) request = new GetHazardParentChecklistTabCommand();

            var result = await _hazardService.GetHazardParentChecklistTabAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetLineChart")]
        [SwaggerOperation("GetHazardLineChart")]
        [SwaggerResponse(200, type: typeof(HazardLineChartViewModel))]
        public async Task<IHttpActionResult> GetHazardLineChartAsync([FromUri] GetHazardLineChartCommand request)
        {
            if (request == null) request = new GetHazardLineChartCommand();

            var result = await _hazardService.GetHazardLineChartAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetTrendSpikeColumnChart")]
        [SwaggerOperation("GetHazardTrendSpikeColumnChart")]
        [SwaggerResponse(200, type: typeof(HazardTrendSpikeColumnChartViewModel))]
        public async Task<IHttpActionResult> GetTrendSpikeColumnChartAsync([FromUri] GetHazardTrendSpikeColumnChartCommand request)
        {
            if (request == null) request = new GetHazardTrendSpikeColumnChartCommand();

            var result = await _hazardService.GetTrendSpikeColumnChartAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetCategoryTables")]
        [SwaggerOperation("GetHazardCategoryTables")]
        [SwaggerResponse(200, type: typeof(List<HazardCategoryTableViewModel>))]
        public async Task<IHttpActionResult> GetHazardCategoryTablesAsync([FromUri] GetHazardCategoryTablesCommand request)
        {
            if (request == null) request = new GetHazardCategoryTablesCommand();

            var result = await _hazardService.GetHazardCategoryTablesAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetPotentialIncident")]
        [SwaggerOperation("GetHazardPotentialIncident")]
        [SwaggerResponse(200, type: typeof(GetHazardPotentialIncidentViewModel))]
        public async Task<IHttpActionResult> GetHazardPotentialIncidentAsync([FromUri] GetHazardPotentialIncidentCommand request)
        {
            if (request == null) request = new GetHazardPotentialIncidentCommand();

            var result = await _hazardService.GetHazardPotentialIncidentAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("RunTrendSpikeJob")]
        [SwaggerOperation("RunTrendSpikeJob")]
        [SwaggerResponse(200, type: typeof(TrendSpikeJobViewModel))]
        public async Task<IHttpActionResult> RunTrendSpikeJob([FromUri] string url, [FromUri] string token, [FromBody] TrendSpikeJobCommand request)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(url);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var serializerSettings = new JsonSerializerSettings();
                serializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
                var content = new StringContent(JsonConvert.SerializeObject(request, serializerSettings));

                var response = await client.PostAsync("api/2.0/jobs/run-now", content);
                if (response.IsSuccessStatusCode)
                {
                    var textResponse = await response.Content.ReadAsStringAsync();
                    return Ok(JsonConvert.DeserializeObject<TrendSpikeJobViewModel>(textResponse));
                }
            }

            return NotFound();
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("CheckTrendSpikeJob")]
        [SwaggerOperation("CheckTrendSpikeJob")]
        [SwaggerResponse(200, type: typeof(TrendSpikeJobStatusViewModel))]
        public async Task<IHttpActionResult> CheckTrendSpikeJob([FromUri] string url, [FromUri] string token, int runId)
        {
            var client = new HttpClient();
            client.BaseAddress = new Uri(url);
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync("/api/2.0/jobs/runs/get?run_id=" + runId);
            if (!response.IsSuccessStatusCode) return NotFound();

            string textResponse = await response.Content.ReadAsStringAsync();
            TrendSpikeJobStatusViewModel jobStatus = JsonConvert.DeserializeObject<TrendSpikeJobStatusViewModel>(textResponse);
            return Ok(jobStatus);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetHazardRiskCalculation")]
        [SwaggerOperation("GetHazardRiskCalculation")]
        [SwaggerResponse(200, type: typeof(HazardRiskCalculationViewModel))]
        public async Task<IHttpActionResult> GetHazardRiskCalculationAsync([FromUri] GetHazardRiskCalculationCommand request)
        {
            if (request == null) request = new GetHazardRiskCalculationCommand();

            var result = await _hazardService.GetHazardRiskCalculationAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("ExportExcelMultipleTab")]
        [SwaggerOperation("ExportExcelHazardMultipleTab")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelHazardMultipleTabAsync([FromBody] ExportExcelHazardMultipleTabCommand request)
        {
            if (request == null) request = new ExportExcelHazardMultipleTabCommand();

            var exportModel = await _hazardService.ExportExcelHazardMultipleTabAsync(request);
            if (exportModel == null || string.IsNullOrEmpty(exportModel.FileName) || exportModel.FileStream == null)
                throw new Exception("Not found");

            var result = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StreamContent(exportModel.FileStream)
            };

            result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = exportModel.FileName };
            result.Content.Headers.ContentType = new MediaTypeHeaderValue(MimeMapping.GetMimeMapping(exportModel.FileName));
            result.Content.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");

            return result;
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetHazardSubCategoryByType")]
        [SwaggerOperation("GetHazardSubCategoryByType")]
        [SwaggerResponse(200, type: typeof(HazardSubCategoryByTypeViewModel))]
        public async Task<IHttpActionResult> GetHazardSubCategoryByType([FromUri] GetHazardSubCategoryByTypeCommand request)
        {
            if (request == null) request = new GetHazardSubCategoryByTypeCommand();

            var result = await _hazardService.GetHazardSubCategoryByTypeAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetLineChartSubCategory")]
        [SwaggerOperation("GetHazardLineChartSubCategory")]
        [SwaggerResponse(200, type: typeof(HazardLineChartViewModel))]
        public async Task<IHttpActionResult> GetHazardLineChartAsync([FromUri] GetHazardSubCategoryLineChartCommand request)
        {
            if (request == null) request = new GetHazardSubCategoryLineChartCommand();

            var result = await _hazardService.GetHazardSubCategoryLineChartAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetHazardSubCategoryTables")]
        [SwaggerOperation("GetHazardSubCategoryTables")]
        [SwaggerResponse(200, type: typeof(List<HazardSubCategoryTableViewModel>))]
        public async Task<IHttpActionResult> GetHazardSubCategoryTables([FromUri] GetHazardSubCategoryTablesCommand request)
        {
            if (request == null) request = new GetHazardSubCategoryTablesCommand();

            var result = await _hazardService.GetHazardSubCategoryTablesAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetHazardPotentialIncidentSubCategory")]
        [SwaggerOperation("GetHazardPotentialIncidentSubCategory")]
        [SwaggerResponse(200, type: typeof(GetHazardPotentialIncidentSubCategoryViewModel))]
        public async Task<IHttpActionResult> GetHazardPotentialIncidentSubCategory([FromUri] GetHazardPotentialIncidentSubCategoryCommand request)
        {
            if (request == null) request = new GetHazardPotentialIncidentSubCategoryCommand();

            var result = await _hazardService.GetHazardPotentialIncidentSubCategoryAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetChecklistTab")]
        [SwaggerOperation("GetHazardChecklistTab")]
        [SwaggerResponse(200, type: typeof(List<HazardChecklistTabViewModel>))]
        public async Task<IHttpActionResult> GetHazardChecklistTab([FromUri] GetHazardChecklistTabCommand request)
        {
            if (request == null) request = new GetHazardChecklistTabCommand();

            var result = await _hazardService.GetHazardChecklistTabAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }
    }
}
