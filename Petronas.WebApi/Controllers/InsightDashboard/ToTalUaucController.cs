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
    [RoutePrefix("v1/TotalUAUC")]
    public class TotalUAUCController : BaseController
    {
        private readonly ITotalUaucService _totalUAUCService;
        ///<Summary>
        /// 
        ///</Summary>
        public TotalUAUCController(ITotalUaucService totalUaucService)
        {
            _totalUAUCService = totalUaucService;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetLineChart")]
        [SwaggerOperation("GetLineChart")]
        [SwaggerResponse(200, type: typeof(TotalUAUCLineChartViewModel))]
        public async Task<IHttpActionResult> GetLineChartAsync([FromUri] GetTotalUAUCLineChartCommand request)
        {
            if (request == null) request = new GetTotalUAUCLineChartCommand();

            var result = await _totalUAUCService.GetLineChartAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchTotalUAUC")]
        [SwaggerResponse(200, type: typeof(PaginatedResult<TotalUAUCItemViewModel>))]
        public async Task<IHttpActionResult> SearchAsync([FromBody] SearchTotalUAUCCommand command)
        {
            var result = await _totalUAUCService.SearchAsync(command);
            return Ok(result);
        }

        /// <summary>
        /// Export Excel Total UAUC
        /// </summary>
        [HttpGet]
        [Route("ExportExcel")]
        [SwaggerOperation("exportExcel")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelAsync([FromUri] TotalUAUCExportExcelCommand command)
        {
            var exportModel = await _totalUAUCService.ExportExcelAsync(command);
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
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetTotalManHoursLineChart")]
        [SwaggerOperation("GetTotalManHoursLineChart")]
        [SwaggerResponse(200, type: typeof(TotalManHoursLineChartViewModel))]
        public async Task<IHttpActionResult> GetTotalManHoursLineChartAsync([FromUri] GetTotalManHoursLineChartCommand request)
        {
            if (request == null) request = new GetTotalManHoursLineChartCommand();

            var result = await _totalUAUCService.GetTotalManHoursLineChartAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetTotalManHoursTab")]
        [SwaggerOperation("GetTotalManHoursTab")]
        [SwaggerResponse(200, type: typeof(List<TotalManHoursTabViewModel>))]
        public async Task<IHttpActionResult> GetTotalManHoursTabAsync([FromUri] GetTotalManHoursTabCommand request)
        {
            if (request == null) request = new GetTotalManHoursTabCommand();

            var result = await _totalUAUCService.GetTotalManHoursTabAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }
    }
}
