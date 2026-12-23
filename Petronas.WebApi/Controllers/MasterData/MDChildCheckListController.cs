using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.MDCheckList;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.MasterData.CheckList;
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
    [RoutePrefix("v1/childCheckList")]
    public class MdChildCheckListController : BaseController
    {
        private readonly ICheckListService _service;
        ///<Summary>
        /// 
        ///</Summary>
        public MdChildCheckListController(ICheckListService service)
        {
            _service = service;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchChildCheckList")]
        [SwaggerResponse(200, type: typeof(CheckListViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no ChildCheckList was not found")]
        public async Task<IHttpActionResult> SearchChildCheckList([FromBody] SearchChildCheckListCommand filter)
        {
            var result = await _service.SearchChildCheckListAsync(filter);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("{id}")]
        [SwaggerOperation("GetChildCheckList")]
        [SwaggerResponse(200, type: typeof(CheckListViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Child Check List was not found")]
        public async Task<IHttpActionResult> GetChildCheckList(Guid id)
        {
            var cmd = new GetByIdCommand
            {
                Id = id
            };

            var result = await _service.GetAsync(cmd);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route]
        [SwaggerOperation("CreateChildCheckList")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> CreateChildCheckList([FromBody] CreateUpdateCheckListViewModel body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var cmd = new CreateUpdateChildCheckListCommand
            {
                Name = body.CheckList,
                Description = body.Description,
                Type = body.Type,
                ParentId = body.ParentId,
                IsActive = body.IsActive,  //optional
                SapuraEnergyCategory = body.SapuraEnergyCategory,
                VelestoCategory = body.VelestoCategory,
            };

            var result = await _service.CreateUpdateChildCheckListAsync(cmd);

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPut]
        [Route]
        [SwaggerOperation("UpdateChildCheckList")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> UpdateChildCheckList([FromBody] CreateUpdateCheckListViewModel body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var cmd = new CreateUpdateChildCheckListCommand
            {
                Id = body.Id, //optional
                Name = body.CheckList,
                Description = body.Description,
                Type = body.Type,
                ParentId = body.ParentId,
                IsActive = body.IsActive,  //optional
                SapuraEnergyCategory = body.SapuraEnergyCategory,
                VelestoCategory = body.VelestoCategory,
            };

            var result = await _service.CreateUpdateChildCheckListAsync(cmd);

            return Ok(result);
        }
    }
}
