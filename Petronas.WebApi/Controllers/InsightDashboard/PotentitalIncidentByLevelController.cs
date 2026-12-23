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
    [RoutePrefix("v1/PotentialIncidentByLevel")]
    public class PotentialIncidentByLevelController : BaseController
    {
        private readonly IPotentialIncidentByLevelService _potentialIncidentByLevelService;
        ///<Summary>
        /// 
        ///</Summary>
        public PotentialIncidentByLevelController(IPotentialIncidentByLevelService potentialIncidentByBuService)
        {
            _potentialIncidentByLevelService = potentialIncidentByBuService;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetColumnChart")]
        [SwaggerOperation("GetPotentialIncidentByLevelColumnChart")]
        [SwaggerResponse(200, type: typeof(PotentialIncidentByLevelColumnChartViewModel))]
        public async Task<IHttpActionResult> GetColumnChartAsync([FromUri] GetPotentialIncidentByLevelColumnChartCommand request)
        {
            if (request == null) request = new GetPotentialIncidentByLevelColumnChartCommand();

            var result = await _potentialIncidentByLevelService.GetColumnChart(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetDonutChart")]
        [SwaggerOperation("GetPotentialIncidentByLevelDonutChart")]
        [SwaggerResponse(200, type: typeof(PotentialIncidentByLevelDonutChartViewModel))]
        public async Task<IHttpActionResult> GetDonutChartAsync([FromUri] GetPotentialIncidentByLevelDonutChartCommand request)
        {
            if (request == null) request = new GetPotentialIncidentByLevelDonutChartCommand();

            var result = await _potentialIncidentByLevelService.GetDonutChartAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetTab")]
        [SwaggerOperation("GetPotentialIncidentByLevelTab")]
        [SwaggerResponse(200, type: typeof(List<PotentialIncidentByLevelTabViewModel>))]
        public async Task<IHttpActionResult> GetTabAsync([FromUri] GetPotentialIncidentByLevelTabCommand request)
        {
            if (request == null) request = new GetPotentialIncidentByLevelTabCommand();

            var result = await _potentialIncidentByLevelService.GetTabAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchPotentialIncidentByLevel")]
        [SwaggerResponse(200, type: typeof(PaginatedResult<PotentialIncidentItemByLevelViewModel>))]
        public async Task<IHttpActionResult> SearchAsync([FromBody] SearchPotentialIncidentByLevelCommand request)
        {
            var result = await _potentialIncidentByLevelService.SearchAsync(request);
            return Ok(result);
        }

        /// <summary>
        /// Export Excel Potential Incident By Level
        /// </summary>
        [HttpGet]
        [Route("ExportExcel")]
        [SwaggerOperation("exportExcel")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelAsync([FromUri] PotentialIncidentByLevelExportExcelCommand command)
        {
            var exportModel = await _potentialIncidentByLevelService.ExportExcelAsync(command);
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
        [HttpPost]
        [Route("ExportExcelMultipleTab")]
        [SwaggerOperation("ExportExcelMultipleTab")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelMultipleTabAsync([FromBody] ExportExcelPotentialIncidentByLevelMultipleTabCommand request)
        {
            if (request == null) request = new ExportExcelPotentialIncidentByLevelMultipleTabCommand();

            var exportModel = await _potentialIncidentByLevelService.ExportExcelMultipleTabAsync(request);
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
    }
}
