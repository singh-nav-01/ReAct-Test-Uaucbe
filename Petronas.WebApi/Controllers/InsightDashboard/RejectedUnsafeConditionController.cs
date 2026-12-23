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
    [RoutePrefix("v1/RejectedUnsafeCondition")]
    public class RejectedUnsafeConditionController : BaseController
    {
        private readonly IRejectedUnsafeConditionService _rejectedUnsafeConditionService;
        ///<Summary>
        /// 
        ///</Summary>
        public RejectedUnsafeConditionController(IRejectedUnsafeConditionService rejectedUnsafeConditionService)
        {
            _rejectedUnsafeConditionService = rejectedUnsafeConditionService;
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetColumnChart")]
        [SwaggerOperation("GetColumnChart")]
        [SwaggerResponse(200, type: typeof(RejectedUnsafeConditionColumnChartViewModel))]
        public async Task<IHttpActionResult> GetLineChartAsync([FromUri] GetRejectedUnsafeConditionColumnChartCommand request)
        {
            if (request == null) request = new GetRejectedUnsafeConditionColumnChartCommand();

            var result = await _rejectedUnsafeConditionService.GetColumnChartAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchRejectedUnsafeCondition")]
        [SwaggerResponse(200, type: typeof(PaginatedResult<RejectedUnsafeConditionItemViewModel>))]
        public async Task<IHttpActionResult> SearchAsync([FromBody] SearchRejectedUnsafeConditionCommand command)
        {
            var result = await _rejectedUnsafeConditionService.SearchAsync(command);
            return Ok(result);
        }

        /// <summary>
        /// Export Excel Rejected Unsafe Condition
        /// </summary>
        [HttpGet]
        [Route("ExportExcel")]
        [SwaggerOperation("exportExcel")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelAsync([FromUri] RejectedUnsafeConditionExportExcelCommand command)
        {
            var exportModel = await _rejectedUnsafeConditionService.ExportExcelAsync(command);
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
