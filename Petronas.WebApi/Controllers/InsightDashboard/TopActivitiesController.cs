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
    [RoutePrefix("v1/TopActivities")]
    public class TopActivitiesController : BaseController
    {
        private readonly ITopActivitiesService _topActivitiesService;
        ///<Summary>
        /// 
        ///</Summary>
        public TopActivitiesController(ITopActivitiesService topActivitiesService)
        {
            _topActivitiesService = topActivitiesService;
        }

        ///<Summary>
        /// Get Top Activities - Pie Chart
        ///</Summary>
        [HttpGet]
        [Route("GetPieChart")]
        [SwaggerOperation("GetPieChart")]
        [SwaggerResponse(200, type: typeof(TopActivitiesPieChartViewModel[]))]
        public async Task<IHttpActionResult> GetTopActivitiesPieChartAsync([FromUri] GetTopActivitiesPieChartCommand request)
        {
            if (request == null) request = new GetTopActivitiesPieChartCommand();

            var result = await _topActivitiesService.GetTopActivitiesPieChartAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// Get Top Activities Sub Category- Pie Chart
        ///</Summary>
        [HttpGet]
        [Route("GetSubCategoryPieChart")]
        [SwaggerOperation("GetSubCategoryPieChart")]
        [SwaggerResponse(200, type: typeof(TopActivitiesSubCategoryPieChartViewModel[]))]
        public async Task<IHttpActionResult> GetTopActivitiesSubCategoryPieChartAsync([FromUri] GetTopActivitiesSubCategoryPieChartCommand request)
        {
            if (request == null) request = new GetTopActivitiesSubCategoryPieChartCommand();

            var result = await _topActivitiesService.GetTopActivitiesSubCategoryPieChartAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Export Excel Top Activities
        /// </summary>
        [HttpGet]
        [Route("ExportExcel")]
        [SwaggerOperation("exportExcel")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelAsync([FromUri] TopActivitiesExportExcelCommand command)
        {
            var exportModel = await _topActivitiesService.ExportExcelAsync(command);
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
        [Route("filter")]
        [SwaggerOperation("SearchTopActivities")]
        [SwaggerResponse(200, type: typeof(PaginatedResult<TopActivitiesItemViewModel>))]
        public async Task<IHttpActionResult> SearchAsync([FromBody] SearchTopActivitiesCommand command)
        {
            var result = await _topActivitiesService.SearchAsync(command);
            return Ok(result);
        }
    }
}
