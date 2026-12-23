using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Services;
using Petronas.Domain.ViewModel;
using Swashbuckle.Swagger.Annotations;
using System;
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
    [RoutePrefix("v1/NearMiss")]
    public class NearMissController : BaseController
    {
        private readonly INearMissService _nearMissService;
        ///<Summary>
        /// 
        ///</Summary>
        public NearMissController(INearMissService nearMissService)
        {
            _nearMissService = nearMissService;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetLineChart")]
        [SwaggerOperation("GetLineChart")]
        [SwaggerResponse(200, type: typeof(NearMissLineChartViewModel))]
        public async Task<IHttpActionResult> GetLineChartAsync([FromUri] GetNearMissLineChartCommand request)
        {
            if (request == null) request = new GetNearMissLineChartCommand();

            var result = await _nearMissService.GetLineChartAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// 
        /// </summary>
        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchNearMiss")]
        [SwaggerResponse(200, type: typeof(PaginatedResult<TotalUAUCItemViewModel>))]
        public async Task<IHttpActionResult> SearchAsync([FromBody] SearchNearMissCommand command)
        {
            var result = await _nearMissService.SearchAsync(command);
            return Ok(result);
        }

        /// <summary>
        /// Export Excel Hazard
        /// </summary>
        [HttpGet]
        [Route("ExportExcel")]
        [SwaggerOperation("exportExcel")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelAsync([FromUri] NearMissExportExcelCommand command)
        {
            var exportModel = await _nearMissService.ExportExcelAsync(command);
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
