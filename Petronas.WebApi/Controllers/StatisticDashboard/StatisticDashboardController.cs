using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.StatisticDashboard;
using Petronas.Domain.Services.StatisticDashboard;
using Petronas.Domain.ViewModel.FindingActionItem;
using Petronas.Domain.ViewModel.StatisticDashboard;
using Swashbuckle.Swagger.Annotations;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.StatisticDashboard
{
    [RoutePrefix("v1/statistic")]
    public class StatisticDashboardController : BaseController
    {
        private readonly IStatisticDashboardService _statisticDashboardService;

        public StatisticDashboardController(IStatisticDashboardService statisticDashboardService)
        {
            _statisticDashboardService = statisticDashboardService;
        }

        [HttpGet]
        [Route("getUAUCSOColumnChartByStatus")]
        [SwaggerOperation("GetUAUCSOColumnChartByStatus")]
        [SwaggerResponse(200, type: typeof(UAUCSOColumnChartByStatusViewModel))]
        public async Task<IHttpActionResult> GetUAUCSOColumnChartByStatus(
            [FromUri] GetUAUCSOColumnChartByStatusCommand request)
        {
            if (request == null)
                request = new GetUAUCSOColumnChartByStatusCommand();

            var result = await _statisticDashboardService.GetColumnChartAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }


        [HttpGet]
        [Route("getUAUCSODonutChartByStatus")]
        [SwaggerOperation("GetUAUCByLevelDonutChart")]
        [SwaggerResponse(200, type: typeof(UAUCSODonutChartByStatusViewModel))]
        public async Task<IHttpActionResult> GetDonutChartAsync([FromUri] GetUAUCSODonutChartByStatusCommand request)
        {
            if (request == null) request = new GetUAUCSODonutChartByStatusCommand();

            var result = await _statisticDashboardService.GetDonutChartAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Get ActionItem By Status
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("getActionItemByStatus")]
        [SwaggerOperation("GetActionItemByStatus")]
        [SwaggerResponse(200, type: typeof(PaginatedResult<ActionItemViewModel>))]
        public async Task<IHttpActionResult> GetActionItemByStatusAsync([FromUri] GetListActionItemDoughnutCommand request)
        {
            if (request == null) request = new GetListActionItemDoughnutCommand();

            var result = await _statisticDashboardService.GetActionItemByStatus(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Export ActionItem By Status
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        //[HttpPost]
        //[Route("exportActionItemByStatus")]
        //[SwaggerOperation("ExportActionItemByStatus")]
        //public async Task<IHttpActionResult> ExportActionItemByStatusAsync(
        //    [FromUri] GetListActionItemDoughnutCommand request)
        //{
        //    if (request == null) request = new GetListActionItemDoughnutCommand();
        //    request.IsExport = true;
        //    var result = await _statisticDashboardService.GetActionItemByStatus(request);
        //    var columns = new Dictionary<string, string>();
        //    columns.Add("ActionItemNo", "Action Item Id");
        //    columns.Add("ActionDescription", "Action Item Description");
        //    columns.Add("ActionStatus", "Action Item No");
        //    columns.Add("DueDateDisplay", "Action Item Due Date");
        //    columns.Add("ActionPartyDisplayName", "Action Party");
        //    columns.Add("ActionVerifierDisplayName", "Action Description");

        //    var filterColumns = new Dictionary<string, string>();
        //    filterColumns.Add("Name", "Search Field");
        //    filterColumns.Add("Value", "Search Value");

        //    var filterResult = await _statisticDashboardService.GetFilterConditions(request);
        //    var lstFilterResult = filterResult.Select(t => new {Name = t.Key, Value = t.Value}).ToList();

        //    var ms = new MemoryStream();

        //    ExcelHelper.ExportToExcelWithTwoSheets(lstFilterResult, result.Items.ToList(), ms, "Search Criteria",
        //        "Action Items", filterColumns, columns, GenerateCriteriaColumns(), GenerateActionItemColumns(), true);

        //    //ExcelHelper.ExportToExcel2(ms, result.Items, columns, "Action Item", true, true);

        //    HttpResponseMessage httpResponseMessage = Request.CreateResponse(HttpStatusCode.OK);
        //    httpResponseMessage.Content = new ByteArrayContent(ms.ToArray());
        //    httpResponseMessage.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
        //    {
        //        FileName = "Action Item"
        //    };

        //    httpResponseMessage.Content.Headers.Add("x-filename", "Action Item");
        //    httpResponseMessage.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

        //    var response = ResponseMessage(httpResponseMessage);

        //    return response;
        //}

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("exportActionItemByStatus")]
        [SwaggerOperation("ExportActionItemByStatus")]
        public async Task<HttpResponseMessage> ExportActionItemByStatusAsync([FromUri] GetListActionItemDoughnutCommand request)
        {
            var exportResult = await _statisticDashboardService.ExportActionItemByStatus(request);
            var result = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StreamContent(exportResult.FileStream)
            };
            result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = exportResult.FileName };
            result.Content.Headers.ContentType = new MediaTypeHeaderValue(MimeTypeConstants.SpreadSheet);

            return result;
        }

        private DocumentFormat.OpenXml.Spreadsheet.Columns GenerateCriteriaColumns()
        {
            var columns = new DocumentFormat.OpenXml.Spreadsheet.Columns();

            var count = 1;

            var columnKeyItem = new DocumentFormat.OpenXml.Spreadsheet.Column() { Min = Convert.ToUInt32(count), Max = Convert.ToUInt32(count), Width = 22D, CustomWidth = true, };
            columns.Append(columnKeyItem);
            count++;

            var columnValueItem = new DocumentFormat.OpenXml.Spreadsheet.Column() { Min = Convert.ToUInt32(count), Max = Convert.ToUInt32(count), Width = 77D, CustomWidth = true };
            columns.Append(columnValueItem);

            return columns;
        }

        private DocumentFormat.OpenXml.Spreadsheet.Columns GenerateActionItemColumns()
        {
            var columns = new DocumentFormat.OpenXml.Spreadsheet.Columns();

            //var count = 1;

            //var columnReportNo = new DocumentFormat.OpenXml.Spreadsheet.Column() { Min = Convert.ToUInt32(count), Max = Convert.ToUInt32(count), Width = 66D, CustomWidth = true, };
            //columns.Append(columnReportNo);
            //count++;

            //var columnObservation = new DocumentFormat.OpenXml.Spreadsheet.Column() { Min = Convert.ToUInt32(count), Max = Convert.ToUInt32(count), Width = 66D, CustomWidth = true };
            //columns.Append(columnObservation);
            //count++;

            //var columnHazardClassification = new DocumentFormat.OpenXml.Spreadsheet.Column() { Min = Convert.ToUInt32(count), Max = Convert.ToUInt32(count), Width = 32D, CustomWidth = true };
            //columns.Append(columnHazardClassification);
            //count++;
            //var columnHazardDescription = new DocumentFormat.OpenXml.Spreadsheet.Column() { Min = Convert.ToUInt32(count), Max = Convert.ToUInt32(count), Width = 80D, CustomWidth = true, };
            //columns.Append(columnHazardDescription);
            //count++;

            //var columnStopWorkValue = new DocumentFormat.OpenXml.Spreadsheet.Column() { Min = Convert.ToUInt32(count), Max = Convert.ToUInt32(count), Width = 15D, CustomWidth = true, };
            //columns.Append(columnStopWorkValue);
            //count++;

            //var columnReporter = new DocumentFormat.OpenXml.Spreadsheet.Column() { Min = Convert.ToUInt32(count), Max = Convert.ToUInt32(count), Width = 29D, CustomWidth = true, };
            //columns.Append(columnReporter);

            for (var i = 1; i <= 6; i++)
            {
                var column = new DocumentFormat.OpenXml.Spreadsheet.Column() { Min = Convert.ToUInt32(i), Max = Convert.ToUInt32(i), Width = 66D, CustomWidth = true, };
                columns.Append(column);
            }

            return columns;
        }

        [HttpGet]
        [Route("getUAUCSOColumnChartbyCheckList")]
        [SwaggerOperation("GetUAUCSOColumnChartbyCheckList")]
        [SwaggerResponse(200, type: typeof(UAUCSOColumnChartbyCheckListViewModel))]
        public async Task<IHttpActionResult> GetUAUCSOColumnChartbyCheckList(
            [FromUri] GetUAUCSOColumnChartbyCheckListCommand request)
        {
            if (request == null) request = new GetUAUCSOColumnChartbyCheckListCommand();

            var result = await _statisticDashboardService.GetUAUCSOColumnChartbyCheckList(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet]
        [Route("getUAUCTotalObservation")]
        [SwaggerOperation("GetUAUCTotalObservation")]
        [SwaggerResponse(200, type: typeof(UAUCTotalObservationViewModel))]
        public async Task<IHttpActionResult> GetUAUCTotalObservation(
            [FromUri] GetUAUCTotalObservationCommand request)
        {
            if (request == null) request = new GetUAUCTotalObservationCommand();

            var result = await _statisticDashboardService.GetUAUCTotalObservation(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet]
        [Route("getHighestDepartmentReporter")]
        [SwaggerOperation("GetHighestDepartmentReporter")]
        [SwaggerResponse(200, type: typeof(HighestDepartmentReporterViewModel))]
        public async Task<IHttpActionResult> GetHighestDepartmentReporter(
            [FromUri] GetHighestDepartmentReporterCommand request)
        {
            if (request == null) request = new GetHighestDepartmentReporterCommand();

            var result = await _statisticDashboardService.GetHighestDepartmentReporter(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet]
        [Route("getHighestReporter")]
        [SwaggerOperation("GetHighestReporter")]
        [SwaggerResponse(200, type: typeof(HighestReporterViewModel))]
        public async Task<IHttpActionResult> GetHighestReporter([FromUri] GetHighestReporterCommand request)
        {
            if (request == null) request = new GetHighestReporterCommand();

            var result = await _statisticDashboardService.GetHighestReporter(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost]
        [Route("exportUaucsoByChecklist")]
        [SwaggerOperation("ExportUaucsoByChecklist")]
        public async Task<HttpResponseMessage> ExportUaucsoByChecklist([FromBody] ExportToExcelCLCommand request)
        {

            var exportSoByCheckListResult = await _statisticDashboardService.ExportSoByCheckListAsync(request);
            var stream = new MemoryStream(exportSoByCheckListResult.Content.ToArray());

            var result = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StreamContent(stream)
            };

            result.Content.Headers.ContentDisposition =
                new ContentDispositionHeaderValue("attachment") { FileName = exportSoByCheckListResult.FileName };
            result.Content.Headers.ContentType =
                new MediaTypeHeaderValue(MimeTypeConstants.SpreadSheet);

            return result;
        }

        [HttpGet]
        [Route("getHighestDepartmentReporterRemoteWork")]
        [SwaggerOperation("getHighestDepartmentReporterRemoteWork")]
        [SwaggerResponse(200, type: typeof(HighestDepartmentReporterRemoteWorkViewModel))]
        public async Task<IHttpActionResult> GetHighestDepartmentReporterRemoteWork(
            [FromUri] GetHighestDepartmentReporterRemoteWorkCommand request)
        {
            if (request == null) request = new GetHighestDepartmentReporterRemoteWorkCommand();

            var result = await _statisticDashboardService.GetHighestDepartmentReporterRemoteWork(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet]
        [Route("getHighestReporterRemoteWork")]
        [SwaggerOperation("GetHighestReporterRemoteWork")]
        [SwaggerResponse(200, type: typeof(HighestReporterRemoteWorkViewModel))]
        public async Task<IHttpActionResult> GetHighestReporterRemoteWork([FromUri] GetHighestReporterRemoteWorkCommand request)
        {
            if (request == null) request = new GetHighestReporterRemoteWorkCommand();

            var result = await _statisticDashboardService.GetHighestReporterRemoteWork(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }
    }
}
