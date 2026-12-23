using Petronas.Domain.Commands;
using Petronas.Domain.Services;
using Petronas.Domain.ViewModel.MasterData;
using Swashbuckle.Swagger.Annotations;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.MasterData
{
    ///<Summary>
    /// 
    ///</Summary>
    [RoutePrefix("v1/incident")]
    public class IncidentController : BaseController
    {
        private readonly IIncidentService _service;

        ///<Summary>
        /// 
        ///</Summary>
        public IncidentController(IIncidentService service)
        {
            _service = service;
        }

        /// <summary>
        /// Search
        /// </summary>
        [HttpPost]
        [Route("search")]
        [SwaggerOperation("Search Incident")]
        [SwaggerResponse(200, type: typeof(IncidentViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no MDEnterprise or MDLocation was not found")]
        public async Task<IHttpActionResult> SearchEnterprise([FromBody] SearchIncidentCommand filter)
        {
            var result = await _service.SearchAsync(filter);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// 
        /// </summary>
        [HttpPost]
        [Route("upload")]
        [SwaggerOperation("Upload")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no Item was not found")]
        public virtual async Task<HttpResponseMessage> UploadAsync([FromBody] UploadIncidentCommand command)
        {
            var model = await _service.UploadAsync(command);
            if (model == null)
                return new HttpResponseMessage(HttpStatusCode.NotFound);

            var result = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = model.FileStream != null ? new StreamContent(model.FileStream) : new StreamContent(new MemoryStream())
            };

            result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = model.FileName };
            result.Content.Headers.ContentType = new MediaTypeHeaderValue(MimeMapping.GetMimeMapping(model.FileName));
            result.Content.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition, SuccessfullyRecord, FailedRecord");
            result.Content.Headers.Add("SuccessfullyRecord", model.SuccessRecords.ToString());
            result.Content.Headers.Add("FailedRecord", model.FailedRecords.ToString());
            return result;
        }
    }
}