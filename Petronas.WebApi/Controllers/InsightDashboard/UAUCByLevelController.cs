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
    [RoutePrefix("v1/UAUCByLevel")]
    public class UAUCByLevelController : BaseController
    {
        private readonly IUAUCByLevelService _iuaucByLevelService;
        ///<Summary>
        /// 
        ///</Summary>
        public UAUCByLevelController(IUAUCByLevelService iuaucByBuService)
        {
            _iuaucByLevelService = iuaucByBuService;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetColumnChart")]
        [SwaggerOperation("GetUAUCByLevelColumnChart")]
        [SwaggerResponse(200, type: typeof(UAUCByLevelColumnChartViewModel))]
        public async Task<IHttpActionResult> GetColumnChartAsync([FromUri] GetUAUCByLevelColumnChartCommand request)
        {
            if (request == null) request = new GetUAUCByLevelColumnChartCommand();

            var result = await _iuaucByLevelService.GetColumnChartAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetDonutChart")]
        [SwaggerOperation("GetUAUCByLevelDonutChart")]
        [SwaggerResponse(200, type: typeof(UAUCByLevelDonutChartViewModel))]
        public async Task<IHttpActionResult> GetDonutChartAsync([FromUri] GetUAUCByLevelDonutChartCommand request)
        {
            if (request == null) request = new GetUAUCByLevelDonutChartCommand();

            var result = await _iuaucByLevelService.GetDonutChartAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetTab")]
        [SwaggerOperation("GetUAUCByLevelTab")]
        [SwaggerResponse(200, type: typeof(List<UAUCByLevelTabViewModel>))]
        public async Task<IHttpActionResult> GetTabAsync([FromUri] GetUAUCByLevelTabCommand request)
        {
            if (request == null) request = new GetUAUCByLevelTabCommand();

            var result = await _iuaucByLevelService.GetTabAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchUAUCByLevel")]
        [SwaggerResponse(200, type: typeof(PaginatedResult<UAUCByLevelItemViewModel>))]
        public async Task<IHttpActionResult> SearchUAUCByLevelAsync([FromBody] SearchUAUCByLevelCommand command)
        {
            var result = await _iuaucByLevelService.SearchUAUCByLevelAsync(command);
            return Ok(result);
        }

        /// <summary>
        /// Export Excel UAUC By Level
        /// </summary>
        [HttpPost]
        [Route("ExportExcel")]
        [SwaggerOperation("exportExcel")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelAsync([FromBody] UAUCByLevelExportExcelCommand command)
        {
            var exportModel = await _iuaucByLevelService.ExportExcelAsync(command);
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

        /// <summary>
        /// Export Excel UAUC By Level
        /// </summary>
        [HttpGet]
        [Route("ExportExcelActionItem")]
        [SwaggerOperation("exportExcel")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelActionItemAsync([FromUri] ExportExcelActionItemCommand command)
        {
            var exportModel = await _iuaucByLevelService.ExportExcelActionItemAsync(command);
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
        [Route("SearchActionItemByReport")]
        [SwaggerOperation("SearchActionItemByReport")]
        [SwaggerResponse(200, type: typeof(PaginatedResult<ActionItemByReportViewModel>))]
        public async Task<IHttpActionResult> SearchActionItemByReportAsync([FromUri] SearchActionItemByReportCommand command)
        {
            var result = await _iuaucByLevelService.SearchActionItemByReportAsync(command);
            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("ExportExcelMultipleTab")]
        [SwaggerOperation("ExportExcelMultipleTab")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelMultipleTabAsync([FromBody] ExportExcelUAUCByLevelMultipleTabCommand request)
        {
            if (request == null) request = new ExportExcelUAUCByLevelMultipleTabCommand();

            var exportModel = await _iuaucByLevelService.ExportExcelMultipleTabAsync(request);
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
        [Route("ExportExcelActionItemMultipleTab")]
        [SwaggerOperation("ExportExcelActionItemMultipleTab")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelActionItemMultipleTabAsync([FromBody] ExportExcelActionItemMultipleTabCommand request)
        {
            if (request == null) request = new ExportExcelActionItemMultipleTabCommand();

            var exportModel = await _iuaucByLevelService.ExportExcelActionItemMultipleTabAsync(request);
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
