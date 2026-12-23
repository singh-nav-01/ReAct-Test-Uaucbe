using Petronas.Domain.Commands.StatisticDashboard;
using Petronas.Domain.Services.StatisticDashboard;
using Petronas.Domain.ViewModel.StatisticDashboard;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.StatisticDashboard
{
    [RoutePrefix("v1/submissionTracker")]
    public class SubmissionTrackerDashboardController : BaseController
    {
        private readonly ISubmissionTrackerDashboardService _submissionTrackerService;

        public SubmissionTrackerDashboardController(ISubmissionTrackerDashboardService submissionTrackerService)
        {
            _submissionTrackerService = submissionTrackerService;
        }

        [HttpGet]
        [Route("submisstionByIndividuals")]
        [SwaggerOperation("GetSubmisstionByIndividuals")]
        [SwaggerResponse(200, type: typeof(SubmisstionByIndividualsViewModel))]
        public async Task<IHttpActionResult> GetSubmisstionByIndividuals([FromUri] GetSubmisstionByIndividualsCommand request)
        {
            if (request == null)
                request = new GetSubmisstionByIndividualsCommand();

            var result = await _submissionTrackerService.GetSubmisstionByIndividualsAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet]
        [Route("submisstionDetailByIndividual")]
        [SwaggerOperation("submisstionDetailByIndividual")]
        [SwaggerResponse(200, type: typeof(SubmisstionDetailByIndividualViewModel))]
        public async Task<IHttpActionResult> GetSubmisstionDetailByIndividual([FromUri] GetSubmisstionDetailByIndividualCommand request)
        {
            if (request == null)
                request = new GetSubmisstionDetailByIndividualCommand();

            var result = await _submissionTrackerService.GetSubmisstionDetailByIndividualAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet]
        [Route("submisstionByWeek")]
        [SwaggerOperation("GetSubmisstionByWeek")]
        [SwaggerResponse(200, type: typeof(SubmisstionByWeekViewModel))]
        public async Task<IHttpActionResult> GetSubmisstionByWeek([FromUri] GetSubmisstionByWeekCommand request)
        {
            if (request == null)
                request = new GetSubmisstionByWeekCommand();

            var result = await _submissionTrackerService.GetSubmisstionByWeekAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet]
        [Route("overallSubmission")]
        [SwaggerOperation("GetOverallSubmission")]
        [SwaggerResponse(200, type: typeof(OverallSubmissionViewModel))]
        public async Task<IHttpActionResult> GetOverallSubmission([FromUri] GetOverallSubmissionCommand request)
        {
            if (request == null)
                request = new GetOverallSubmissionCommand();

            var result = await _submissionTrackerService.GetOverallSubmissionAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet]
        [Route("overallSubmissionDetail")]
        [SwaggerOperation("OverallSubmissionDetail")]
        [SwaggerResponse(200, type: typeof(OverallSubmissionDetailViewModel))]
        public async Task<IHttpActionResult> GetOverallSubmissionDetail([FromUri] OverallSubmissionDetailCommand request)
        {
            if (request == null)
                request = new OverallSubmissionDetailCommand();

            var result = await _submissionTrackerService.GetOverallSubmissionDetailAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("exportExcelSubmissionByIndividuals")]
        [SwaggerOperation("ExportExcelSubmissionByIndividuals")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelSubmissionByIndividuals([FromBody] ExportExcelSubmissionByIndividualsCommand request)
        {
            if (request == null) request = new ExportExcelSubmissionByIndividualsCommand();

            var exportModel = await _submissionTrackerService.ExportExcelSubmissionByIndividualsAsync(request);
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
        [Route("exportExcelOverallSubmission")]
        [SwaggerOperation("ExportExcelOverallSubmission")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelOverallSubmission([FromBody] ExportExcelOverallSubmissionCommand request)
        {
            if (request == null) request = new ExportExcelOverallSubmissionCommand();

            var exportModel = await _submissionTrackerService.ExportExcelOverallSubmissionAsync(request);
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
        [Route("exportExcelSubmissionDetailByIndividual")]
        [SwaggerOperation("ExportExcelSubmissionDetailByIndividual")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelSubmissionDetailByIndividual([FromBody] ExportExcelSubmissionDetailByIndividualCommand request)
        {
            if (request == null) request = new ExportExcelSubmissionDetailByIndividualCommand();

            var exportModel = await _submissionTrackerService.ExportExcelSubmissionDetailByIndividualAsync(request);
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
        [Route("exportExcelOverallSubmissionDetail")]
        [SwaggerOperation("ExportExcelOverallSubmissionDetail")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelOverallSubmissionDetail([FromBody] ExportExcelOverallSubmissionDetailCommand request)
        {
            if (request == null) request = new ExportExcelOverallSubmissionDetailCommand();

            var exportModel = await _submissionTrackerService.ExportExcelOverallSubmissionDetailAsync(request);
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
