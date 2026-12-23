using Petronas.Domain.Commands.MasterData.LatestTimestamp;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.MasterData;
using Swashbuckle.Swagger.Annotations;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.MasterData
{
    ///<Summary>
    /// 
    ///</Summary>
    [RoutePrefix("v1/latestTimestamp")]
    public class LatestTimestampController : BaseController
    {

        private readonly ILatestTimestampService _service;
        ///<Summary>
        /// 
        ///</Summary>
        public LatestTimestampController(ILatestTimestampService service)
        {
            _service = service;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route]
        [SwaggerOperation("LatestTimestamp")]
        [SwaggerResponse(200, type: typeof(LatestTimestampViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the LatestTimestamp was not found")]
        public async Task<IHttpActionResult> GetLatestTimestamp(LatestTimestampCommand request)
        {
            var result = await _service.GetLatestTimestampAsync(request);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }


    }
}