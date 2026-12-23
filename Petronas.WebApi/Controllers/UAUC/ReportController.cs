using Petronas.Core.Common;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Services.UAUC;
using Swashbuckle.Swagger.Annotations;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.UAUC
{
    public class ReportController : BaseController
    {
        private readonly IReportService _reportService;

        public ReportController(IReportService service)
        {
            _reportService = service;
        }

        [HttpPost]
        [Route("v1/report/search")]
        [SwaggerOperation("Search Report")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no UAUCReport was not found")]
        public async Task<IHttpActionResult> SearchReport([FromBody] UAUCReportViewCommand searchCriteria)
        {
            switch (searchCriteria.ReportName)
            {
                case 0:
                    return await SearchReportByLocation(searchCriteria);
                case 1:
                    return await SearchReportByObserverName(searchCriteria);
                case 2:
                    return await SearchReportByHazardClassification(searchCriteria);
                case 3:
                    return await SearchReportByDepartment(searchCriteria);
                default:
                    return NotFound("No Report was found");
            }
        }

        [HttpPost]
        [Route("v1/report/export")]
        [SwaggerOperation("Export Report")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no UAUCReport was not found")]
        public async Task<HttpResponseMessage> ExportReport([FromBody] ExportReportingCommand searchCriteria)
        {
            var reportFilterCommand = new UAUCReportViewCommand()
            {
                ReportName = searchCriteria.ReportName,
                FromMonth = searchCriteria.FromMonth,
                ToMonth = searchCriteria.ToMonth,
                InYear = searchCriteria.InYear,
                DepartmentId = searchCriteria.DepartmentId,
                ObserverCategoryId = searchCriteria.ObserverCategoryId,
                Reporter = searchCriteria.Reporter,
                LocationIds = searchCriteria.LocationIds,
                IsExport = true,
            };

            switch (reportFilterCommand.ReportName)
            {
                case 0:
                    var uaucLocationReports = await _reportService.SearchReportByLocationAsync(reportFilterCommand);
                    searchCriteria.FilterLocationData = uaucLocationReports.Items.ToList();
                    break;
                case 1:
                    var uaucObserverReports = await _reportService.SearchReportByObserverNameAsync(reportFilterCommand);
                    searchCriteria.FilterObserverNameData = uaucObserverReports.Items.ToList();
                    break;
                case 2:
                    var uaucHazardReports = await _reportService.SearchReportByHazardClassificationAsync(reportFilterCommand);
                    searchCriteria.FilterHazardData = uaucHazardReports.Items.ToList();
                    var uaucHazardChart = await _reportService.GetReportByHazardClassificationChartAsync(reportFilterCommand);
                    searchCriteria.HazardChartData = uaucHazardChart;
                    break;
                case 3:
                    await SearchReportByDepartment(reportFilterCommand);
                    break;
            }

            return await ExportToExcel(searchCriteria);
        }

        [HttpPost]
        [Route("v1/report/getHazaradChartInfo")]
        public async Task<IHttpActionResult> GetReportByHazardClassificationChart([FromBody] UAUCReportViewCommand searchCriteria)
        {
            var result = await _reportService.GetReportByHazardClassificationChartAsync(searchCriteria);

            return Ok(result);
        }

        #region Export
        private async Task<HttpResponseMessage> ExportToExcel([FromBody] ExportReportingCommand searchCriteria)
        {
            //var uaucReports = await _reportService.SearchReportByHazardClassificationAsync(reportFilterCommand);
            //searchCriteria.FilterData = uaucReports.Items.ToList();
            var fileResult = await _reportService.ExportToExcelAsync(searchCriteria);
            var stream = new MemoryStream(fileResult.Content);

            var result = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StreamContent(stream)
            };

            result.Content.Headers.ContentDisposition =
                new ContentDispositionHeaderValue("attachment") { FileName = fileResult.FileName };
            result.Content.Headers.ContentType =
                new MediaTypeHeaderValue(MimeTypeConstants.SpreadSheet);
            return result;
        }

        //private async Task<HttpResponseMessage> ExportToPDF([FromBody] ExportReportingCommand searchCriteria)
        //{
        //    var resultData = await _reportService.ExportToPDFAsync(searchCriteria);
        //    var stream = new MemoryStream(resultData.Content);
        //    var result = new HttpResponseMessage
        //    {
        //        StatusCode = HttpStatusCode.OK,
        //        Content = new StreamContent(stream)
        //    };

        //    result.Content.Headers.ContentDisposition =
        //                      new ContentDispositionHeaderValue("attachment") { FileName = resultData.FileName };
        //    result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
        //    return result;
        //}
        #endregion

        #region Search Reporting
        private async Task<IHttpActionResult> SearchReportByLocation([FromBody] UAUCReportViewCommand searchCriteria)
        {
            var uaucReports = await _reportService.SearchReportByLocationAsync(searchCriteria);

            return Ok(uaucReports);
        }

        private async Task<IHttpActionResult> SearchReportByObserverName([FromBody] UAUCReportViewCommand searchCriteria)
        {
            var uaucReports = await _reportService.SearchReportByObserverNameAsync(searchCriteria);

            return Ok(uaucReports);
        }

        private async Task<IHttpActionResult> SearchReportByHazardClassification([FromBody] UAUCReportViewCommand searchCriteria)
        {
            var uaucReports = await _reportService.SearchReportByHazardClassificationAsync(searchCriteria);

            return Ok(uaucReports);
        }

        private async Task<IHttpActionResult> SearchReportByDepartment([FromBody] UAUCReportViewCommand searchCriteria)
        {
            return Ok();
        }
        #endregion
    }
}