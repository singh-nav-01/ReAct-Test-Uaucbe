using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Services;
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
    [RoutePrefix("v1/PotentialIncident")]
    public class PotentialIncidentController : BaseController
    {
        private readonly IPotentialIncidentService _potentialIncidentService;

        ///<Summary>
        /// 
        ///</Summary>
        public PotentialIncidentController(IPotentialIncidentService potentialIncidentService)
        {
            _potentialIncidentService = potentialIncidentService;
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetLineChart")]
        [SwaggerOperation("GetLineChart")]
        [SwaggerResponse(200, type: typeof(PotentialIncidentLineChartViewModel))]
        public async Task<IHttpActionResult> GetLineChartAsync([FromUri] GetPotentialIncidentLineChartCommand request)
        {
            if (request == null) request = new GetPotentialIncidentLineChartCommand();

            var result = await _potentialIncidentService.GetLineChartAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchPotentialIncident")]
        [SwaggerResponse(200, type: typeof(PaginatedResult<PotentialIncidentItemViewModel>))]
        public async Task<IHttpActionResult> SearchAsync([FromBody] SearchPotentialIncidentCommand command)
        {
            var result = await _potentialIncidentService.SearchAsync(command);
            return Ok(result);
        }

        /// <summary>
        /// Export Excel PotentialIncident
        /// </summary>
        [HttpGet]
        [Route("ExportExcel")]
        [SwaggerOperation("exportExcel")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelAsync([FromUri] PotentialIncidentExportExcelCommand command)
        {
            var exportModel = await _potentialIncidentService.ExportExcelAsync(command);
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
        [Route("GetHazard")]
        [SwaggerOperation("GetPotentialIncidentHazard")]
        [SwaggerResponse(200, type: typeof(HazardPotentialIncidentViewModel))]
        public async Task<IHttpActionResult> GetHazardAsync([FromUri] GetPotentialIncidentHazardCommand request)
        {
            if (request == null) request = new GetPotentialIncidentHazardCommand();

            var result = await _potentialIncidentService.GetHazardAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetCategoryTables")]
        [SwaggerOperation("GetCategoryTablesPotentialIncident")]
        [SwaggerResponse(200, type: typeof(List<CategoryTablePotentialIncidentViewModel>))]
        public async Task<IHttpActionResult> GetCategoryTableAsync([FromUri] GetPotentialIncidentCategoryTablesCommand request)
        {
            if (request == null) request = new GetPotentialIncidentCategoryTablesCommand();

            var result = await _potentialIncidentService.GetCategoryTablesAsync(request);
            return Ok(result);
        }

        ///<Summary>
        /// Get Potential Incident Sub Category
        ///</Summary>
        [HttpGet]
        [Route("SubCategory/GetLineChart")]
        [SwaggerOperation("SubCategory/GetLineChart")]
        [SwaggerResponse(200, type: typeof(PISubCategoryLineChartViewModel))]
        public async Task<IHttpActionResult> GetSubCategoryLineChartAsync([FromUri] GetPISubCategoryLineChartCommand request)
        {
            if (request == null) request = new GetPISubCategoryLineChartCommand();

            var result = await _potentialIncidentService.GetSubCategoryLineChartAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// Get Potential Incident FireExplosion Pie Chart
        ///</Summary>
        [HttpGet]
        [Route("GetFireExplosionPieChart")]
        [SwaggerOperation("GetFireExplosionPieChart")]
        [SwaggerResponse(200, type: typeof(PotentialIncidentPieChartViewModel))]
        public async Task<IHttpActionResult> GetPotentialIncidentFireExplosionPieChartAsync([FromUri] GetPotentialIncidentFireExplosionPieChartCommand request)
        {
            if (request == null) request = new GetPotentialIncidentFireExplosionPieChartCommand();

            var result = await _potentialIncidentService.GetPotentialIncidentFireExplosionPieChartAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// Get Potential Incident LOPC Pie Chart
        ///</Summary>
        [HttpGet]
        [Route("GetLopcPieChart")]
        [SwaggerOperation("GetLopcPieChart")]
        [SwaggerResponse(200, type: typeof(PotentialIncidentPieChartViewModel))]
        public async Task<IHttpActionResult> GetPotentialIncidentLopcPieChartAsync([FromUri] GetPotentialIncidentLopcPieChartCommand request)
        {
            if (request == null) request = new GetPotentialIncidentLopcPieChartCommand();

            var result = await _potentialIncidentService.GetPotentialIncidentLopcPieChartAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }
    }
}
