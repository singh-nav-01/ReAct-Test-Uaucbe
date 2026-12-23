using Petronas.Core.Common;
using Petronas.Domain.Commands;
using Petronas.Domain.Services;
using Petronas.WebApi.Filters;
using Swashbuckle.Swagger.Annotations;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers
{
    [RoutePrefix("v1/fiveStarRatingSubmission")]
    public class FiveStarRatingSubmissionController : BaseController
    {
        private readonly IFiveStarRatingSubmissionService _fiveStarRatingSubmissionService;
        ///<Summary>
        /// 
        ///</Summary>
        public FiveStarRatingSubmissionController(IFiveStarRatingSubmissionService service)
        {
            _fiveStarRatingSubmissionService = service;
        }
        [HttpPost]
        [Route("fiveStarRatingSubmission")]
        [SwaggerOperation("FiveStarRatingSubmission")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> FiveStarRatingSubmission([FromBody] FiveStarRatingSubmissionCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var result = await _fiveStarRatingSubmissionService.CreateAsync(body);

            return Ok(result != null && result.IsSuccess && result.Data);
        }
        [HttpPost]
        [Route("getAverageFiveStarRatingDonutChart")]
        [SwaggerOperation("GetAverageFiveStarRatingDonutChart")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the mdLocation was not found")]
        public async Task<IHttpActionResult> GetAverageFiveStarRatingDonutChart([FromBody] AverageFiveStarRatingViewModelCommand request)
        {
            if (request == null) request = new AverageFiveStarRatingViewModelCommand();

            var mdLocation = await _fiveStarRatingSubmissionService.GetAverageFiveStarRatingDonutChartAsync(request);

            if (mdLocation == null)
            {
                return NotFound();
            }

            return Ok(mdLocation);
        }

        [HttpPost]
        [Route("searchAverageFiveStarRating")]
        [SwaggerOperation("GetAverageFiveStarRating")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the mdLocation was not found")]
        public async Task<IHttpActionResult> GetAverageFiveStarRating([FromBody] SearchAverageFiveStarRatingViewModelCommand request)
        {
            if (request == null) request = new SearchAverageFiveStarRatingViewModelCommand();

            var mdLocation = await _fiveStarRatingSubmissionService.SearchAverageFiveStarRatingAsync(request);

            if (mdLocation == null)
            {
                return NotFound();
            }

            return Ok(mdLocation);
        }

        [HttpPost]
        [Route("export")]
        [SwaggerOperation("Export Five Star Rating")]
        public async Task<HttpResponseMessage> Export([FromBody] SearchAverageFiveStarRatingViewModelCommand command)
        {
            var exportResult = await _fiveStarRatingSubmissionService.ExportAsync(command);
            var result = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StreamContent(exportResult.FileStream)
            };
            result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = exportResult.FileName };
            result.Content.Headers.ContentType = new MediaTypeHeaderValue(MimeTypeConstants.SpreadSheet);
            result.Content.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
            return result;
        }
    }
}
