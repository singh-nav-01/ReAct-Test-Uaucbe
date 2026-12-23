using Petronas.Domain.Commands.MasterData.Enumeration;
using Petronas.Domain.Services.MasterData;
using Swashbuckle.Swagger.Annotations;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.MasterData
{
    ///<Summary>
    /// 
    ///</Summary>
    [RoutePrefix("v1/enumeration")]
    public class EnumerationController : BaseController
    {
        private readonly IEnumerationService _service;
        ///<Summary>
        /// 
        ///</Summary>
        public EnumerationController(IEnumerationService service)
        {
            _service = service;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("getEnumerationItemsForSelection")]
        [SwaggerOperation("GetEnumerationItemsForSelection")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the EnumerationItems was not found")]
        public async Task<IHttpActionResult> GetEnumerationItemsForSelection([FromUri] string type, [FromUri] bool includeInactive = false)
        {
            var cmd = new GetEnumerationItemsCommand
            {
                EnumerationName = type,
                IncludeInactive = includeInactive
            };

            var result = await _service.GetEnumerationItemsForSelectionAsync(cmd);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }
    }
}