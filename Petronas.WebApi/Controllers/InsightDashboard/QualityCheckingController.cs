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
    [RoutePrefix("v1/QualityChecking")]
    public class QualityCheckingController : BaseController
    {
        private readonly IQualityCheckingService _qualityCheckingService;

        ///<Summary>
        /// 
        ///</Summary>
        public QualityCheckingController(IQualityCheckingService qualityCheckingService)
        {
            _qualityCheckingService = qualityCheckingService;
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetDonutChart")]
        [SwaggerOperation("GetQualityCheckingDonutChart")]
        [SwaggerResponse(200, type: typeof(List<QualityCheckingChartViewModel>))]
        public async Task<IHttpActionResult> GetDonutChartAsync([FromUri] GetQualityCheckingDonutChartCommand request)
        {
            if (request == null) request = new GetQualityCheckingDonutChartCommand();

            var result = await _qualityCheckingService.GetDonutChartAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchQualityChecking")]
        [SwaggerResponse(200, type: typeof(PaginatedResult<QualityCheckingItemViewModel>))]
        public async Task<IHttpActionResult> SearchAsync([FromBody] SearchQualityCheckingCommand command)
        {
            var result = await _qualityCheckingService.SearchAsync(command);
            return Ok(result);
        }

        /// <summary>
        /// Export Excel Quality Checking
        /// </summary>
        [HttpGet]
        [Route("ExportExcel")]
        [SwaggerOperation("exportExcel")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelAsync([FromUri] QualityCheckingExportExcelCommand command)
        {
            var exportModel = await _qualityCheckingService.ExportExcelAsync(command);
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