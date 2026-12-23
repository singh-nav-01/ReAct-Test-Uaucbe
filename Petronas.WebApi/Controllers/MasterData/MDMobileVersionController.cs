using Petronas.Domain.Commands.MasterData.MDMobileVersion;
using Petronas.Domain.Services.MasterData;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.MasterData
{
    ///<Summary>
    /// 
    ///</Summary>
    [RoutePrefix("v1/mobileVersion")]
    public class MDMobileVersionController : BaseController
    {
        private readonly IMDMobileVersionService _mdMobileVersionService;
        ///<Summary>
        /// 
        ///</Summary>
        public MDMobileVersionController(IMDMobileVersionService service)
        {
            _mdMobileVersionService = service;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route]
        [SwaggerOperation("UpdateMDMobileVersion")]
        public async Task<IHttpActionResult> UpdateMDMobileVersion(
            [FromBody] UpdateMobileVersionCommand cmd)
        {
            if (cmd == null)
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            // TODO: Implement later
            var result = await _mdMobileVersionService.UpdateAsync(cmd);

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("{id}")]
        [SwaggerOperation("GetMDMobileVersion")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Mobile Version was not found")]
        public async Task<IHttpActionResult> GetMDMobileVersion(Guid id)
        {
            var cmd = new GetMobileVersionCommand()
            {
                Id = id,
            };

            var result = await _mdMobileVersionService.GetAsync(cmd);

            if (result == null)
                return NotFound();

            return Ok(result);
        }
    }
}