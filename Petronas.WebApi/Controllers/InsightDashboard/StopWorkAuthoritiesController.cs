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
    [RoutePrefix("v1/StopWorkAuthorities")]
    public class StopWorkAuthoritiesController : BaseController
    {
        private readonly IStopWorkAuthoritiesService _stopWorkAuthoritiesService;
        ///<Summary>
        /// 
        ///</Summary>
        public StopWorkAuthoritiesController(IStopWorkAuthoritiesService stopWorkAuthoritiesService)
        {
            _stopWorkAuthoritiesService = stopWorkAuthoritiesService;
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetDonutChartByClassification")]
        [SwaggerOperation("GetStopWorkDonutChartByClassification")]
        [SwaggerResponse(200, type: typeof(StopWorkDonutChartByClassificationViewModel))]
        public async Task<IHttpActionResult> GetDonutChartByClassificationAsync([FromUri] GetStopWorkDonutChartByClassificationCommand request)
        {
            if (request == null) request = new GetStopWorkDonutChartByClassificationCommand();

            var result = await _stopWorkAuthoritiesService.GetDonutChartByClassificationAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetDonutChartByLevel")]
        [SwaggerOperation("GetStopWorkDonutChartByLevel")]
        [SwaggerResponse(200, type: typeof(StopWorkDonutChartByClassificationViewModel))]
        public async Task<IHttpActionResult> GetDonutChartByLevelAsync([FromUri] GetStopWorkDonutChartByLevelCommand request)
        {
            if (request == null) request = new GetStopWorkDonutChartByLevelCommand();

            var result = await _stopWorkAuthoritiesService.GetDonutChartByLevelAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetDonutChartByCategory")]
        [SwaggerOperation("GetStopWorkDonutChartByCategory")]
        [SwaggerResponse(200, type: typeof(StopWorkDonutChartByCategoryViewModel))]
        public async Task<IHttpActionResult> GetStopWorkDonutChartByCategoryAsync([FromUri] GetStopWorkDonutChartByCategoryCommand request)
        {
            if (request == null) request = new GetStopWorkDonutChartByCategoryCommand();

            var result = await _stopWorkAuthoritiesService.GetStopWorkDonutChartByCategoryAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetDonutChartByPTWRelated")]
        [SwaggerOperation("GetStopWorkDonutChartByPTWRelated")]
        [SwaggerResponse(200, type: typeof(StopWorkDonutChartByPTWRelatedViewModel))]
        public async Task<IHttpActionResult> GetStopWorkDonutChartByPTWRelatedAsync([FromUri] GetStopWorkDonutChartByPTWRelatedCommand request)
        {
            if (request == null) request = new GetStopWorkDonutChartByPTWRelatedCommand();

            var result = await _stopWorkAuthoritiesService.GetStopWorkDonutChartByPTWRelatedAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchStopWorkAuthorities")]
        [SwaggerResponse(200, type: typeof(PaginatedResult<StopWorkItemViewModel>))]
        public async Task<IHttpActionResult> SearchAsync([FromBody] SearchStopWorkCommand command)
        {
            var result = await _stopWorkAuthoritiesService.SearchAsync(command);
            return Ok(result);
        }

        /// <summary>
        /// Export Excel Stop Work Authorities
        /// </summary>
        [HttpGet]
        [Route("ExportExcel")]
        [SwaggerOperation("exportExcel")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelAsync([FromUri] StopWorkExportExcelCommand command)
        {
            var exportModel = await _stopWorkAuthoritiesService.ExportExcelAsync(command);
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
        [Route("GetStackChart")]
        [SwaggerOperation("GetStopWorkStackChart")]
        [SwaggerResponse(200, type: typeof(StopWorkStackChartViewModel))]
        public async Task<IHttpActionResult> GetStackChartAsync([FromUri] GetStopWorkStopWorkStackChartCommand request)
        {
            if (request == null) request = new GetStopWorkStopWorkStackChartCommand();

            var result = await _stopWorkAuthoritiesService.GetStopWorkStopWorkStackChartAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetDonutChart")]
        [SwaggerOperation("GetStopWorkDonutChartByLevel")]
        [SwaggerResponse(200, type: typeof(StopWorkDonutChartViewModel))]
        public async Task<IHttpActionResult> GetDonutChartAsync([FromUri] GetStopWorkDonutChartCommand request)
        {
            if (request == null) request = new GetStopWorkDonutChartCommand();

            var result = await _stopWorkAuthoritiesService.GetDonutChartAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }
    }
}
