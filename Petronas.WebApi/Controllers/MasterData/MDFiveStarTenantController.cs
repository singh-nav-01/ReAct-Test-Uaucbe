using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData;
using Petronas.Domain.Services;
using Petronas.Domain.ViewModel;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.MasterData
{
    [RoutePrefix("v1/mdFiveStarTenant")]
    public class MDFiveStarTenantController : BaseController
    {
        private readonly IMDFiveStarTenantService _mdFiveStarTenantService;
        ///<Summary>
        /// 
        ///</Summary>
        public MDFiveStarTenantController(IMDFiveStarTenantService service)
        {
            _mdFiveStarTenantService = service;
        }

        [HttpPost]
        [Route]
        [SwaggerOperation("CreateFiveStarTenant")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> CreateFiveStarTenant([FromBody] CreateMDFiveStarTenantCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var mdLocation = await _mdFiveStarTenantService.CreateAsync(body);

            return Ok(mdLocation);
        }

        [HttpPut]
        [Route]
        [SwaggerOperation("UpdateMDFiveStarTenant")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> UpdateMDFiveStarTenant([FromBody] UpdateMDFiveStarTenantCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var mdLocation = await _mdFiveStarTenantService.UpdateAsync(body);

            return Ok(mdLocation);
        }

        [HttpGet]
        [Route("{id}")]
        [SwaggerOperation("GetMDFiveStarTenant")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the mdLocation was not found")]
        public async Task<IHttpActionResult> GetMDFiveStarTenant(Guid id, [FromUri] bool includeInactive = true)
        {
            var cmd = new GetByIdCommand
            {
                Id = id,
                IncludeInactive = includeInactive
            };

            var mdLocation = await _mdFiveStarTenantService.GetByIdAsync(cmd);

            if (mdLocation == null)
            {
                return NotFound();
            }

            return Ok(mdLocation);
        }

        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchMDFiveStarTenant")]
        [SwaggerResponse(200, type: typeof(MDFiveStarTenantViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no mdLocation was not found")]
        public async Task<IHttpActionResult> SearchFilterMDFiveStarTenants([FromBody] SearchCommand filter)
        {
            var mdLocations = await _mdFiveStarTenantService.SearchAsync(filter);

            if (mdLocations == null)
            {
                return NotFound();
            }

            return Ok(mdLocations);
        }

        [HttpDelete]
        [Route("{id}")]
        [SwaggerOperation("DeleteMDFiveStarTenantById")]
        [SwaggerResponse(200, "Returns the number of userProfile deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteMDFiveStarTenantById(Guid id)
        {
            var cmd = new DeleteMDFiveStarTenantByIdCommand
            {
                Id = id
            };

            var isSuccess = await _mdFiveStarTenantService.DeleteByIdAsync(cmd);

            if (!isSuccess)
            {
                return NotFound();
            }

            return Ok(true);
        }
    }
}
