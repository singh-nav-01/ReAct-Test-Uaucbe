using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.MDCheckList;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.Common;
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
    [RoutePrefix("v1/checkList")]
    public class MdCheckListController : BaseController
    {
        private readonly ICheckListService _service;
        ///<Summary>
        /// 
        ///</Summary>
        public MdCheckListController(ICheckListService service)
        {
            _service = service;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchCheckList")]
        [SwaggerResponse(200, type: typeof(CheckListViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no CheckList was not found")]
        public async Task<IHttpActionResult> SearchCheckList([FromBody] SearchCommand filter)
        {
            var result = await _service.SearchAsync(filter);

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
        [SwaggerOperation("GetCheckList")]
        [SwaggerResponse(200, type: typeof(CheckListViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the CheckList was not found")]
        public async Task<IHttpActionResult> GetCheckList(Guid id)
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
        [SwaggerOperation("CreateCheckList")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> CreateCheckList([FromBody] CreateUpdateCheckListCommand cmd)
        {
            if (cmd == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var result = await _service.CreateUpdateCheckListAsync(cmd);

            return Ok(result);
        }
        ///<Summary>childCheckList
        /// 
        ///</Summary>
        [HttpPut]
        [Route]
        [SwaggerOperation("UpdateCheckList")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> UpdateCheckList([FromBody] CreateUpdateCheckListCommand cmd)
        {
            if (cmd == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var result = await _service.CreateUpdateCheckListAsync(cmd);

            return Ok(result);
        }

        [HttpGet]
        [Route("clone")]
        [SwaggerOperation("Clone Check List")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> CloneChecklist()
        {
            var result = await _service.ChecklistCloneAsync(new ChecklistCloneCommand());

            return Ok(result);
        }

        [HttpGet]
        [Route("triggerTypeLevel")]
        [SwaggerOperation("Trigger Type Level Check List")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> TriggerTypeLevel()
        {
            var result = await _service.TriggerTypeLevelCheckListAsync(new TriggerTypeLevelCheckListCommand());

            return Ok(result);
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("getAllCheckListByEnterpriseId")]
        [SwaggerOperation("getAllCheckListByEnterpriseId")]
        [SwaggerResponse(200, type: typeof(CheckListTreeNodeViewModel))]
        public async Task<IHttpActionResult> GetAllCheckListByEnterpriseId(Guid enterpriseId, string observationType)
        {
            var command = new GetAllCheckListByEnterpriseIdCommand
            {
                EnterpriseId = enterpriseId,
                ObservationType = observationType
            };
            var result = await _service.GetAllCheckListByEnterpriseId(command);

            return Ok(result);
        }
    }
}
