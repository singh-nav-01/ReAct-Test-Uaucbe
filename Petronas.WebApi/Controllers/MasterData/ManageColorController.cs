using Petronas.Domain.Commands;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.MasterData;
using Swashbuckle.Swagger.Annotations;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.MasterData
{
    ///<Summary>
    /// 
    ///</Summary>
    [RoutePrefix("v1/manageColor")]
    public class ManageColorController : BaseController
    {
        private readonly IManageColorService _manageColorService;
        ///<Summary>
        /// 
        ///</Summary>
        public ManageColorController(IManageColorService manageColorService)
        {
            _manageColorService = manageColorService;
        }

        /// <summary>
        /// Update a MDEnterprise
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <response code="404">userRole not found</response>
        [HttpPut]
        [Route("updateColor")]
        [SwaggerOperation("updateColor")]
        [SwaggerResponse(200, type: typeof(MDEnterpriseViewModel))]
        public async Task<IHttpActionResult> UpdateColor([FromBody] UpdateColorCommand request)
        {
            if (request == null)
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            var result = await _manageColorService.UpdateColorAsync(request);
            if (!result)
                return NotFound();

            return Ok(true);
        }
    }
}