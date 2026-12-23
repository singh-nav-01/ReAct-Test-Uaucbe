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
    public class ActionItemActionVerifierController : BaseController
    {

        private readonly IActionItemActionVerifierService _actionItemActionVerifierService;
        ///<Summary>
        /// 
        ///</Summary>
        public ActionItemActionVerifierController(IActionItemActionVerifierService service)
        {
            _actionItemActionVerifierService = service;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/actionItemActionVerifier")]
        [SwaggerOperation("CreateActionItemActionVerifier")]
        [SwaggerResponse(200, type: typeof(ActionItemOtherActionPartyViewModel))]
        public async Task<IHttpActionResult> CreateActionItemActionVerifier([FromBody] CreateActionItemActionVerifierCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var _actionItemActionVerifier = await _actionItemActionVerifierService.CreateAsync(body);

            return Ok(_actionItemActionVerifier);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/actionItemActionVerifier/filter")]
        [SwaggerOperation("SearchActionItemActionVerifier")]
        [SwaggerResponse(200, type: typeof(ActionItemActionVerifierViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no Action Item Action Verifier was not found")]
        public async Task<IHttpActionResult> SearchActionItemActionVerifier([FromBody] SearchActionItemActionVerifierCommand filter)
        {

            var actionItemActionVerifier = await _actionItemActionVerifierService.SearchAsync(filter);

            if (actionItemActionVerifier == null)
            {
                return NotFound();
            }

            return Ok(actionItemActionVerifier);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpDelete]
        [Route("v1/actionItemActionVerifier/{id}")]
        [SwaggerOperation("DeleteActionItemActionVerifier")]
        [SwaggerResponse(200, "Returns the number of ActionItemActionVerifier deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteActionItemActionVerifier(Guid id)
        {
            var cmd = new DeleteActionItemActionVerifierCommand()
            {
                Id = id
            };

            var deleted = await _actionItemActionVerifierService.DeleteAsync(cmd);

            return Ok(deleted);
        }
    }
}
