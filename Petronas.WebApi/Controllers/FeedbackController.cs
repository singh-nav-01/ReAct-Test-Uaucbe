using Petronas.Domain.Commands.Feedback;
using Petronas.Domain.Services;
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
    /// <summary>
    /// 
    /// </summary>
    public class FeedbackController : BaseController
    {
        private readonly IFeedbackService _feedbackService;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="feedbackService"></param>
        public FeedbackController(IFeedbackService feedbackService)
        {
            _feedbackService = feedbackService;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("v1/feedback")]
        public async Task<IHttpActionResult> CreateAsync(FeedbackCreateCommand command)
        {
            var result = await _feedbackService.Create(command);
            return Ok(result);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("v1/feedback/filter")]
        public async Task<IHttpActionResult> Search([FromBody] FeedbackSearchQuery request)
        {
            var result = await _feedbackService.Search(request);
            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/feedback/exportExcelFeedBack")]
        [SwaggerOperation("ExportExcelFeedBack")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelMultipleTabAsync([FromBody] ExportExcelFeedbackCommand request)
        {
            if (request == null) request = new ExportExcelFeedbackCommand();

            var exportModel = await _feedbackService.ExportExcelFeedBackAsync(request);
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
        [Route("v1/feedback/reviewInFeedback")]
        [SwaggerOperation("ReviewInFeedback")]
        [SwaggerResponse(200, type: typeof(ReviewInFeedbackCommand))]
        public async Task<IHttpActionResult> EndorseUAUCReportInSearch([FromBody] ReviewInFeedbackCommand command)
        {
            var uaucReport = await _feedbackService.ReviewInFeedbackAsync(command);

            return Ok(uaucReport);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("v1/feedback/notificationFeedback")]
        [SwaggerOperation("GetSample")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Sample was not found")]
        public async Task<IHttpActionResult> GetNotificationFeedback()
        {
            var result = await _feedbackService.GetNotificationFeedbackAsync(new GetNotificationFeedbackCommand());

            return Ok(result);
        }
    }
}
