using Petronas.Domain.Commands.MasterData.MDLocationType;
using Petronas.Domain.Services;
using Petronas.Domain.ViewModel;
using Swashbuckle.Swagger.Annotations;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.MasterData
{
    ///<Summary>
    /// 
    ///</Summary>
    [RoutePrefix("v1/mdLocationTypes")]
    public class MDLocationTypeController : BaseController
    {
        private readonly IMDLocationTypeService _mdLocationTypeService;
        ///<Summary>
        /// 
        ///</Summary>
        public MDLocationTypeController(IMDLocationTypeService service)
        {
            _mdLocationTypeService = service;
        }

        /// <summary>
        /// Create mdLocationType
        /// </summary>
        /// <remarks></remarks>
        /// <param name="body">Create a  new mdLocation.</param>
        /// <response code="200">successful operation</response>
        [HttpPost]
        [Route("CreateUpdateMDLocationTypes")]
        [SwaggerOperation("CreateUpdateMDLocationTypes")]
        [SwaggerResponse(200, type: typeof(MDLocationTypeViewModel))]
        public async Task<IHttpActionResult> CreateUpdateLocationTypes([FromBody] CreateUpdateMDLocationTypeCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var mdLocationType = await _mdLocationTypeService.CreateUpdateAsync(body);

            return Ok(mdLocationType);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("getLocationTypesForSelection")]
        [SwaggerOperation("GetLocationTypesForSelection")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the LocationTypes was not found")]
        public async Task<IHttpActionResult> GetLocationTypesForSelection([FromUri] bool includeInactive = false)
        {
            var cmd = new GetLocationTypesCommand
            {
                IncludeInactive = includeInactive
            };

            var result = await _mdLocationTypeService.GetLocationTypesForSelectionAsync(cmd);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }
    }
}
