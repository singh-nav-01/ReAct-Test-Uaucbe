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
    [RoutePrefix("v1/PendingForEndorsementByPotentialIncident")]
    public class PendingForEndorsementByPotentialIncidentController : BaseController
    {
        private readonly IPendingForEndorsementByPotentialIncidentService _service;

        ///<Summary>
        /// 
        ///</Summary>
        public PendingForEndorsementByPotentialIncidentController(IPendingForEndorsementByPotentialIncidentService service)
        {
            _service = service;
        }

        ///<Summary>
        /// Get Pending For Endorsement By Potential Incident - Pie Chart
        ///</Summary>
        [HttpGet]
        [Route("GetPieChart")]
        [SwaggerOperation("GetPieChart")]
        [SwaggerResponse(200, type: typeof(GetPendingForEndorsementByPIPieChartViewModel[]))]
        public async Task<IHttpActionResult> GetTopActivitiesPieChartAsync([FromUri] GetPendingForEndorsementByPIPieChartCommand request)
        {
            if (request == null) request = new GetPendingForEndorsementByPIPieChartCommand();

            var result = await _service.GetTopActivitiesPieChartAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetColumnLineChart")]
        [SwaggerOperation("GetColumnLineChart")]
        [SwaggerResponse(200, type: typeof(PendingForEndorsementByPILineChartViewModel))]
        public async Task<IHttpActionResult> GetColumnLineChartAsync([FromUri] GetPendingForEndorsementByPILineChartCommand request)
        {
            if (request == null) request = new GetPendingForEndorsementByPILineChartCommand();

            var result = await _service.GetColumnLineChartAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchPendingForEndorsementByPotentialIncident")]
        [SwaggerResponse(200, type: typeof(PaginatedResult<PendingForEndorsementByPIItemViewModel>))]
        public async Task<IHttpActionResult> SearchAsync([FromBody] SearchPendingForEndorsementByPICommand command)
        {
            var result = await _service.SearchAsync(command);
            return Ok(result);
        }

        /// <summary>
        /// Export Excel Hazard
        /// </summary>
        [HttpGet]
        [Route("ExportExcel")]
        [SwaggerOperation("exportExcel")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelAsync([FromUri] PendingForEndorsementByPIExportExcelCommand command)
        {
            var exportModel = await _service.ExportExcelAsync(command);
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
