using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.MDFindingCategory;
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
    [RoutePrefix("v1/finding-category")]
    public class MDFindingCategoryController : BaseController
    {
        private readonly IMDFindingCategoryService _mdFindingCategoryService;
        ///<Summary>
        /// 
        ///</Summary>
        public MDFindingCategoryController(IMDFindingCategoryService service)
        {
            _mdFindingCategoryService = service;
        }

        /// <summary>
        ///     Create MDEnterprise
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        [HttpPost]
        [Route]
        [SwaggerOperation("CreateMDFindingCategory")]
        [SwaggerResponse(200, type: typeof(MDEnterpriseViewModel))]
        public async Task<IHttpActionResult> CreateMDFindingCategory(
            [FromBody] CreateMDFindingCategoryCommand cmd)
        {
            if (cmd == null)
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            // TODO: Implement later
            var result = await _mdFindingCategoryService.CreateAsync(cmd);

            return Ok(result);
        }

        /// <summary>
        ///     Search MDEnterprise
        /// </summary>
        /// <remarks></remarks>
        /// <param name="filter"></param>
        /// <response code="200">successful operation</response>
        /// <response code="404">No MDEnterprise found</response>
        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchMDLocationCategory")]
        [SwaggerResponse(200, type: typeof(MDEnterpriseViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no MDEnterprise was not found")]
        public async Task<IHttpActionResult> SearchEnterprise([FromBody] SearchCommand filter)
        {
            var result = await _mdFindingCategoryService.SearchAsync(filter);

            // TODO: Implement later
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        ///     Get a MDEnterprise
        /// </summary>
        /// <param name="id">The id of the MDEnterprise that needs to be retrieved</param>
        /// <param name="includeInactive">Only admin can view inactive items</param>
        /// <response code="404">Cluster not found</response>
        [HttpGet]
        [Route("{id}")]
        [SwaggerOperation("GetMDFindingCategory")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the MDEnterprise was not found")]
        public async Task<IHttpActionResult> GetMDEnterprise(Guid id, [FromUri] bool includeInactive = false)
        {
            var cmd = new GetFindingCategoryByIdCommand()
            {
                Id = id,
                IncludeInactive = includeInactive
            };

            var result = await _mdFindingCategoryService.GetAsync(cmd);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        ///     Update a MD Location Category
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <response code="404">userRole not found</response>
        [HttpPut]
        [Route]
        [SwaggerOperation("UpdateMDLocationCategory")]
        [SwaggerResponse(200, type: typeof(MDEnterpriseViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the user role was not found")]
        public async Task<IHttpActionResult> UpdateMDEnterprise([FromBody] UpdateMDFindingCategoryCommand cmd)
        {
            if (cmd == null)
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            var result = await _mdFindingCategoryService.UpdateAsync(cmd);

            if (!result)
                return NotFound();

            return Ok(true);
        }
    }
}