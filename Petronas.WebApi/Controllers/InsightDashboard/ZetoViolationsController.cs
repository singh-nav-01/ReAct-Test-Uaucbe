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
    [RoutePrefix("v1/ZetoViolations")]
    public class ZetoViolationsController : BaseController
    {
        private readonly IZetoViolationsService _zetoViolationsService;
        ///<Summary>
        /// 
        ///</Summary>
        public ZetoViolationsController(IZetoViolationsService zetoViolationsService)
        {
            _zetoViolationsService = zetoViolationsService;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetTab")]
        [SwaggerOperation("GetZetoTab")]
        [SwaggerResponse(200, type: typeof(List<ZetoTabViewModel>))]
        public async Task<IHttpActionResult> GetTabAsync([FromUri] GetZetoTabCommand request)
        {
            if (request == null) request = new GetZetoTabCommand();

            var result = await _zetoViolationsService.GetTabAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchZeto")]
        [SwaggerResponse(200, type: typeof(PaginatedResult<ZetoItemViewModel>))]
        public async Task<IHttpActionResult> SearchAsync([FromBody] SearchZetoCommand command)
        {
            var result = await _zetoViolationsService.SearchAsync(command);
            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetTabByCategory")]
        [SwaggerOperation("GetZetoTabByCategory")]
        [SwaggerResponse(200, type: typeof(List<ZetoTabByCategoryViewModel>))]
        public async Task<IHttpActionResult> GetTabByCategoryAsync([FromUri] GetZetoTabByCategoryCommand request)
        {
            if (request == null) request = new GetZetoTabByCategoryCommand();

            var result = await _zetoViolationsService.GetTabByCategoryAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetLineChart")]
        [SwaggerOperation("GetZetoLineChart")]
        [SwaggerResponse(200, type: typeof(ZetoLineChartViewModel))]
        public async Task<IHttpActionResult> GetLineChartAsync([FromUri] GetZetoLineChartCommand request)
        {
            if (request == null) request = new GetZetoLineChartCommand();

            var result = await _zetoViolationsService.GetLineChartAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetCategoryTables")]
        [SwaggerOperation("GetZetoCategoryTables")]
        [SwaggerResponse(200, type: typeof(List<ZetoCategoryTablesViewModel>))]
        public async Task<IHttpActionResult> GetCategoryTablesAsync([FromUri] GetZetoCategoryTablesCommand request)
        {
            if (request == null) request = new GetZetoCategoryTablesCommand();

            var result = await _zetoViolationsService.GetCategoryTablesAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetPotentialIncident")]
        [SwaggerOperation("GetZetoPotentialIncident")]
        [SwaggerResponse(200, type: typeof(ZetoPotentialIncidentViewModel))]
        public async Task<IHttpActionResult> GetPotentialIncidentAsync([FromUri] GetZetoPotentialIncidentCommand request)
        {
            if (request == null) request = new GetZetoPotentialIncidentCommand();

            var result = await _zetoViolationsService.GetPotentialIncidentAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Export Excel Zeto
        /// </summary>
        [HttpGet]
        [Route("ExportExcel")]
        [SwaggerOperation("exportExcel")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelAsync([FromUri] ExportExcelZetoCommand command)
        {
            var exportModel = await _zetoViolationsService.ExportExcelAsync(command);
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
        [SwaggerOperation("ExportExcelZetoMultipleTab")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelMultipleTabAsync([FromBody] ExportExcelZetoMultipleTabCommand request)
        {
            if (request == null) request = new ExportExcelZetoMultipleTabCommand();

            var exportModel = await _zetoViolationsService.ExportExcelMultipleTabAsync(request);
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
