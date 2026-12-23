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
    [RoutePrefix("v1/IssuesInSafeObservation")]
    public class IssuesInSafeObservationController : BaseController
    {
        private readonly IIssuesInSafeObservationService _issuesInSafeObservationService;

        ///<Summary>
        /// 
        ///</Summary>
        public IssuesInSafeObservationController(IIssuesInSafeObservationService issuesInSafeObservationService)
        {
            _issuesInSafeObservationService = issuesInSafeObservationService;
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetTab")]
        [SwaggerOperation("GetIssuesInSafeObservationTab")]
        [SwaggerResponse(200, type: typeof(List<IssuesInSafeObservationTabViewModel>))]
        public async Task<IHttpActionResult> GetTabAsync([FromUri] GetIssuesInSafeObservationTabCommand request)
        {
            if (request == null) request = new GetIssuesInSafeObservationTabCommand();

            var result = await _issuesInSafeObservationService.GetTabAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchIssuesInSafeObservation")]
        [SwaggerResponse(200, type: typeof(PaginatedResult<IssuesInSafeObservationItemViewModel>))]
        public async Task<IHttpActionResult> SearchAsync([FromBody] SearchIssuesInSafeObservationCommand command)
        {
            var result = await _issuesInSafeObservationService.SearchAsync(command);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Export Excel Issues In Safe Observation
        /// </summary>
        [HttpGet]
        [Route("ExportExcel")]
        [SwaggerOperation("exportExcel")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelAsync([FromUri] IssuesInSafeObservationExportExcelCommand command)
        {
            var exportModel = await _issuesInSafeObservationService.ExportExcelAsync(command);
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
        [SwaggerOperation("ExportExcelInssuesInSafeObservationMultipleTab")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelIssuesInSafeObservationMultipleTabAsync([FromBody] ExportExcelIssuesInSafeObservationMultipleTabCommand request)
        {
            if (request == null) request = new ExportExcelIssuesInSafeObservationMultipleTabCommand();

            var exportModel = await _issuesInSafeObservationService.ExportExcelIssuesInSafeObservationMultipleTabAsync(request);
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
