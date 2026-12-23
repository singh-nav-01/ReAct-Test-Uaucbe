using Petronas.Core.Common;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Services.UAUC;
using Petronas.Domain.ViewModel.UAUC;
using Swashbuckle.Swagger.Annotations;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers
{
    ///<Summary>
    /// 
    ///</Summary>
    public class PopupReportController : BaseController
    {
        private readonly IPopupReportService _popupReportService;
        ///<Summary>
        /// 
        ///</Summary>
        public PopupReportController(IPopupReportService service)
        {
            _popupReportService = service;
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/popupReport/filter")]
        [SwaggerOperation("SearchPopupCReport")]
        [SwaggerResponse(200, type: typeof(UaucReportViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no UAUCReport was not found")]
        public async Task<IHttpActionResult> SearchPopupCReport([FromBody] UAUCReportSearchPopupCommand filter)
        {
            var uaucReports = await _popupReportService.SearchPopupAsync(filter);
            if (uaucReports == null)
                return NotFound();

            return Ok(uaucReports);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/popupReport/export")]
        [SwaggerOperation("ExportPopupReport")]
        public async Task<HttpResponseMessage> ExportPopupReport([FromBody] UAUCReportSearchPopupCommand filter)
        {
            var exportModel = await _popupReportService.ExportPopupAsync(filter);
            var result = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StreamContent(exportModel.FileStream)
            };

            result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = exportModel.FileName };
            result.Content.Headers.ContentType = new MediaTypeHeaderValue(MimeTypeConstants.SpreadSheet);
            return result;
        }
    }
}
