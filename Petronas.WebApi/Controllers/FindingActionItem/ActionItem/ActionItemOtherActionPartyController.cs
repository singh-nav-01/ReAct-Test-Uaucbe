using Petronas.Domain.Commands.FindingActionItem;
using Petronas.Domain.Services.UAUC;
using Petronas.Domain.ViewModel.FindingActionItem;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers
{
    ///<Summary>
    /// 
    ///</Summary>
    public class ActionItemOtherActionPartyController : BaseController
    {

        private readonly IActionItemOtherActionPartyService _actionItemOtherActionPartyService;
        ///<Summary>
        /// 
        ///</Summary>
        public ActionItemOtherActionPartyController(IActionItemOtherActionPartyService service)
        {
            _actionItemOtherActionPartyService = service;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/actionItemOtherActionParty")]
        [SwaggerOperation("CreateActionItemOtherActionParty")]
        [SwaggerResponse(200, type: typeof(ActionItemOtherActionPartyViewModel))]
        public async Task<IHttpActionResult> CreateActionItemOtherActionParty([FromBody] CreateActionItemOtherActionPartyCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var _actionItemOtherActionParty = await _actionItemOtherActionPartyService.CreateAsync(body);

            return Ok(_actionItemOtherActionParty);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/actionItemOtherActionParty/filter")]
        [SwaggerOperation("SearchActionItemOtherActionParty")]
        [SwaggerResponse(200, type: typeof(ActionItemOtherActionPartyViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no ActionItemOtherActionParty was not found")]
        public async Task<IHttpActionResult> SearchActionItemOtherActionParty([FromBody] SearchActionItemOtherActionPartyCommand filter)
        {

            var actionItemOtherActionParty = await _actionItemOtherActionPartyService.SearchAsync(filter);

            if (actionItemOtherActionParty == null)
            {
                return NotFound();
            }

            return Ok(actionItemOtherActionParty);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpDelete]
        [Route("v1/actionItemOtherActionParty/{id}")]
        [SwaggerOperation("DeleteActionItemOtherActionParty")]
        [SwaggerResponse(200, "Returns the number of Action Item Other Action Party deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteActionItemOtherActionParty(Guid id)
        {
            var cmd = new DeleteActionItemOtherActionPartyCommand()
            {
                Id = id
            };

            var deleted = await _actionItemOtherActionPartyService.DeleteAsync(cmd);

            return Ok(deleted);
        }
    }
}
