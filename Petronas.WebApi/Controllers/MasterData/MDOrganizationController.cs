using Petronas.Domain.Commands.MasterData.MDOrganization;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.MasterData;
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
    [RoutePrefix("v1/organization")]
    public class MDOrganizationController : BaseController
    {
        private readonly IMDOrganizationService _mdOrganizationService;
        ///<Summary>
        /// 
        ///</Summary>
        public MDOrganizationController(IMDOrganizationService service)
        {
            _mdOrganizationService = service;
        }

        /// <summary>
        ///     Create MDOrganization
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        [HttpPost]
        [Route]
        [SwaggerOperation("CreateMDOrganization")]
        public async Task<IHttpActionResult> CreateMDOrganization(
            [FromBody] CreateMDOrganizationCommand cmd)
        {
            if (cmd == null)
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            // TODO: Implement later
            var result = await _mdOrganizationService.CreateAsync(cmd);

            return Ok(result);
        }
        /// <summary>
        ///     Search MDOrganization
        /// </summary>
        /// <remarks></remarks>
        /// <param name="filter"></param>
        /// <response code="200">successful operation</response>
        /// <response code="404">No MDEnterprise found</response>
        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchMDOrganization")]
        [SwaggerResponse(200, type: typeof(MDOrganizationViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no MDOrganization was not found")]
        public async Task<IHttpActionResult> SearchMDOrganization([FromBody] SearchMdOrganizationCommand filter)
        {
            var result = await _mdOrganizationService.SearchAsync(filter);

            // TODO: Implement later
            if (result == null)
                return NotFound();

            return Ok(result);
        }
        /// <summary>
        ///     Get a MDOrganization
        /// </summary>
        /// <param name="id">The id of the MDOrganization that needs to be retrieved</param>
        /// <param name="includeInactive">Only admin can view inactive items</param>
        /// <response code="404">Cluster not found</response>
        [HttpGet]
        [Route("{id}")]
        [SwaggerOperation("GetMDOrganization")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the MDOrganization was not found")]
        public async Task<IHttpActionResult> GetMDOrganization(Guid id, [FromUri] bool includeInactive = false)
        {
            var cmd = new GetOrganizationByIdCommand()
            {
                Id = id,
                IncludeInactive = includeInactive
            };

            var result = await _mdOrganizationService.GetAsync(cmd);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        ///     Update a MDOrganization
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <response code="404">userRole not found</response>
        [HttpPut]
        [Route]
        [SwaggerOperation("UpdateMDOrganization")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the organization was not found")]
        public async Task<IHttpActionResult> UpdateMDOrganization([FromBody] UpdateMdOrganizationCommand cmd)
        {
            if (cmd == null)
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            var result = await _mdOrganizationService.UpdateAsync(cmd);

            if (!result)
                return NotFound();

            return Ok(true);
        }

    }
}