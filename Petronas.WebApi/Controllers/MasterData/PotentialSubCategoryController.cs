using Petronas.Domain.Commands;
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
    [RoutePrefix("v1/PotentialSubCategory")]
    public class PotentialSubCategoryController : BaseController
    {
        private readonly IPotentialSubCategoryService _service;

        ///<Summary>
        /// 
        ///</Summary>
        public PotentialSubCategoryController(IPotentialSubCategoryService service)
        {
            _service = service;
        }

        /// <summary>
        /// Sync data from UAUCAnalyticSubcategory to MDSubCategoryColor
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Sync")]
        [SwaggerOperation("Sync SubCategoryColor")]
        [SwaggerResponse(200, type: typeof(bool))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no GetAllPotentialSubCategory was not found")]
        public async Task<IHttpActionResult> SyncAsync([FromBody] SyncPotentialSubCategoryCommand request)
        {
            var result = await _service.SyncAsync(request);
            return Ok(result);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetAll")]
        [SwaggerOperation("GetAllPotentialSubCategory")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no GetAllPotentialSubCategory was not found")]
        public async Task<IHttpActionResult> GetAllAsync([FromUri] GetAllPotentialSubCategoryCommand request)
        {
            if (request == null)
                request = new GetAllPotentialSubCategoryCommand();

            var result = await _service.GetAllAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("")]
        [SwaggerOperation("UpdatePotentialSubCategory")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> UpdateAsync([FromBody] UpdatePotentialSubCategoryCommand request)
        {
            if (request == null)
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            var result = await _service.UpdateAsync(request);
            return Ok(result);
        }
    }
}