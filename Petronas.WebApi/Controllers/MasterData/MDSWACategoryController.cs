using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.MDSWACategory;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel;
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
    [RoutePrefix("v1/swa-category")]
    public class MdswaCategoryController : BaseController
    {
        private readonly IMdswaCategoryService _mdSWACategoryService;
        ///<Summary>
        /// 
        ///</Summary>
        public MdswaCategoryController(IMdswaCategoryService service)
        {
            _mdSWACategoryService = service;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route]
        [SwaggerOperation("CreateMDSWACategory")]
        [SwaggerResponse(200, type: typeof(MDEnterpriseViewModel))]
        public async Task<IHttpActionResult> CreateMDSWACategory(
            [FromBody] CreateMDSwaCategoryCommand cmd)
        {
            if (cmd == null)
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            // TODO: Implement later
            var result = await _mdSWACategoryService.CreateAsync(cmd);

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchMDSWACategory")]
        [SwaggerResponse(200, type: typeof(MdswaCategoryViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no MDSWA was not found")]
        public async Task<IHttpActionResult> SearchMDSWACategory([FromBody] SearchCommand filter)
        {
            var result = await _mdSWACategoryService.SearchAsync(filter);

            // TODO: Implement later
            if (result == null)
                return NotFound();

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("{id}")]
        [SwaggerOperation("GetMDSWACategory")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the MDSWA was not found")]
        public async Task<IHttpActionResult> GetMDSWA(Guid id, [FromUri] bool includeInactive = false)
        {
            var cmd = new GetSwaCategoryByIdCommand()
            {
                Id = id,
                IncludeInactive = includeInactive
            };

            var result = await _mdSWACategoryService.GetAsync(cmd);

            if (result == null)
                return NotFound();

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPut]
        [Route]
        [SwaggerOperation("UpdateMDSWACategory")]
        [SwaggerResponse(200, type: typeof(MdswaCategoryViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the MDSWACategory was not found")]
        public async Task<IHttpActionResult> UpdateMDEnterprise([FromBody] UpdateMDSwaCategoryCommand cmd)
        {
            if (cmd == null)
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            var result = await _mdSWACategoryService.UpdateAsync(cmd);

            if (!result)
                return NotFound();

            return Ok(true);
        }
    }
}