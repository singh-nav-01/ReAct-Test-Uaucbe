using Petronas.Domain.Commands;
using Petronas.Domain.Commands.FindingActionItem;
using Petronas.Domain.Services.UAUC;
using Petronas.Domain.ViewModel.FindingActionItem;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers
{
    ///<Summary>
    /// 
    ///</Summary>
    [RoutePrefix("v1/findingActionItem")]
    public class FindingAndActionItemsController : BaseController
    {
        #region Properties

        private readonly IFindingActionItemService _findingAndActionItemService;

        #endregion

        #region Constructor
        ///<Summary>
        /// 
        ///</Summary>
        public FindingAndActionItemsController(IFindingActionItemService service)
        {
            _findingAndActionItemService = service;
        }

        #endregion

        #region Methods Finding
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("")]
        [SwaggerOperation("CreateFinding")]
        [SwaggerResponse(200, type: typeof(FindingViewModel))]
        public async Task<IHttpActionResult> CreateUAUCFinding([FromBody] FindingCreateCommand body)
        {
            if (body == null)
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            var finding = await _findingAndActionItemService.CreateAsync(body);

            return Ok(finding);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("getFinding/{id}")]
        [SwaggerOperation("GetFinding")]
        [SwaggerResponse(200, type: typeof(FindingViewModel))]
        public async Task<IHttpActionResult> GetFindingById([FromUri] Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var getByIdCommand = new GetByIdCommand
            {
                Id = id
            };

            var finding = await _findingAndActionItemService.GetFindingById(getByIdCommand);

            return Ok(finding);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchFinding")]
        [SwaggerResponse(200, type: typeof(FindingViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no Finding was not found")]
        public async Task<IHttpActionResult> SearchUAUCFinding([FromBody] FindingSearchCommand filter)
        {
            var findings = await _findingAndActionItemService.SearchAsync(filter);

            if (findings == null)
                return NotFound();

            return Ok(findings);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("getFindingId")]
        [SwaggerOperation("GetFindingById")]
        [SwaggerResponse(200, type: typeof(FindingViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Finding was not found")]
        public async Task<IHttpActionResult> GetUAUCFindingByUaucReportId([FromBody] FindingSearchCommand command)
        {

            var finding = await _findingAndActionItemService.GetAsync(command);

            if (finding == null) return NotFound();

            return Ok(finding);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpDelete]
        [Route("{id}")]
        [SwaggerOperation("DeleteFinding")]
        [SwaggerResponse(200, "Returns the number of Finding deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteUAUCFinding(Guid id)
        {
            var cmd = new FindingDeleteByIdCommand
            {
                Id = id
            };

            var deleted = await _findingAndActionItemService.DeleteAsync(cmd);

            return Ok(deleted);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPut]
        [Route("")]
        [SwaggerOperation("UpdateFinding")]
        [SwaggerResponse(200, type: typeof(FindingViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Finding was not found")]
        public async Task<IHttpActionResult> UpdateUAUCFinding([FromBody] FindingUpdateCommand body)
        {
            if (body == null)
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            var result = await _findingAndActionItemService.UpdateAsync(body);

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("CheckHasFinding")]
        [SwaggerOperation("CheckHasFinding")]
        [SwaggerResponse(200, type: typeof(CheckHasFindingCommand))]
        public async Task<IHttpActionResult> CheckHasFinding([FromBody] CheckHasFindingCommand command)
        {
            if (command == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }
            var finding = await _findingAndActionItemService.CheckHasFinding(command);

            return Ok(finding);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("CheckHasActionItem")]
        [SwaggerOperation("CheckHasActionItem")]
        [SwaggerResponse(200, type: typeof(CheckHasActionItemCommand))]
        public async Task<IHttpActionResult> CheckHasActionItem([FromBody] CheckHasActionItemCommand command)
        {
            if (command == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }
            var actionitem = await _findingAndActionItemService.CheckHasActionItem(command);

            return Ok(actionitem);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("SubmitAllFinding")]
        [SwaggerOperation("SubmitAllFinding")]
        [SwaggerResponse(200, type: typeof(SubmitAllFindingCommand))]
        public async Task<IHttpActionResult> SubmitAllFinding([FromBody] SubmitAllFindingCommand command)
        {
            if (command == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }
            var finding = await _findingAndActionItemService.SubmitAllFinding(command);

            return Ok(finding);
        }

        #endregion
        ///<Summary>
        /// 
        ///</Summary>
        #region Methods Action Item
        [HttpPost]
        [Route("actionItemFilter")]
        [SwaggerOperation("GetActionItem")]
        [SwaggerResponse(200, type: typeof(ActionItemViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Action Item was not found")]
        public async Task<IHttpActionResult> SearchActionItemFilter([FromBody] ActionItemSearchCommand body)
        {
            if (body == null)
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            var actionItem = await _findingAndActionItemService.SearchActionItemFilter(body);

            return Ok(actionItem);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("getActionItemById/{id}")]
        [SwaggerOperation("GetActionItem")]
        [SwaggerResponse(200, type: typeof(ActionItemViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Action Item was not found")]
        public async Task<IHttpActionResult> GetActionItemById([FromUri] Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var command = new GetByIdCommand
            {
                Id = id
            };

            var actionItem = await _findingAndActionItemService.GetActionItemById(command);

            return Ok(actionItem);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("getActionItemByFindingId")]
        [SwaggerOperation("GetActionItemFindingId")]
        [SwaggerResponse(200, type: typeof(ActionItemViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Action Item was not found")]
        public async Task<IHttpActionResult> GetActionItemByFindinggId([FromBody] ActionItemSearchCommand command)
        {

            var finding = await _findingAndActionItemService.GetActionItemByFindingIdAsync(command);

            if (finding == null) return NotFound();

            return Ok(finding);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("actionItem")]
        [SwaggerOperation("AddActionItem")]
        public async Task<IHttpActionResult> AddActionItemAsync([FromBody] CreateActionItemCommand command)
        {
            if (command == null)
            {
                command = new CreateActionItemCommand();
                Validate(command);
            }
            command.ORCFIds = new List<Guid>();
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var findingIdResult = await _findingAndActionItemService.CreateActionItemAsync(command);

            return Ok(findingIdResult);

        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPut]
        [Route("actionItem")]
        [SwaggerOperation("EditActionItem")]
        public async Task<IHttpActionResult> EditActionItemAsync([FromBody] ActionItemUpdateCommand command)
        {
            if (command == null)
            {
                command = new ActionItemUpdateCommand();
                Validate(command);
            }
            command.ORCFIds = new List<Guid>();
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var statusResult = await _findingAndActionItemService.UpdateActionItemAsync(command);

            return Ok(statusResult);

        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpDelete]
        [Route("deleteActionItemById/{id}")]
        [SwaggerOperation("DeleteActionItem")]
        [SwaggerResponse(200, "Returns the number of Action deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteActionItemById([FromUri] Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var command = new DeleteByIdCommand
            {
                Id = id
            };

            var actionItem = await _findingAndActionItemService.DeleteActionItemById(command);

            return Ok(actionItem);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("countActionItem")]
        [SwaggerOperation("CountActionItem")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Action Item was not counted")]
        public async Task<IHttpActionResult> CountActionItem([FromBody] ActionItemCountCommand body)
        {
            if (body == null)
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            var actionItem = await _findingAndActionItemService.CountActionItem(body);

            return Ok(actionItem);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("revisedDueDate")]
        [SwaggerOperation("RevisedDueDate")]
        public async Task<IHttpActionResult> RevisedDueDate([FromBody] RevisedDueDateCommand command)
        {
            if (command == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var result = await _findingAndActionItemService.RevisedDueDateAsync(command);

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("reassignActionParty")]
        [SwaggerOperation("reassignActionParty")]
        public async Task<IHttpActionResult> ReassignActionPartyAsync([FromBody] ReassignActionPartyCommand command)
        {
            if (command == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var result = await _findingAndActionItemService.ReassignActionPartyAsync(command);

            return Ok(result);

        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("revertReassignActionParty")]
        [SwaggerOperation(("revertReassignActionParty"))]
        public async Task<IHttpActionResult> RevertReassignActionPartyAsync([FromBody] RevertReassignActionPartyCommand command)
        {
            if (command == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            }

            var result = await _findingAndActionItemService.RevertReassignActionPartyAsync(command);

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("revertRevisedDueDate")]
        [SwaggerOperation("RevertRevisedDueDate")]
        public async Task<IHttpActionResult> RevertRevisedDueDate([FromBody] RevertRevisedDueDateCommand command)
        {
            if (command == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var result = await _findingAndActionItemService.RevertRevisedDueDateAsync(command);

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("approveReassignActionParty")]
        [SwaggerOperation("approveReassignActionParty")]
        public async Task<IHttpActionResult> ApproveReassignActionPartyAsync([FromBody] ApproveReassignActionPartyCommand command)
        {
            if (command == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            }

            var result = await _findingAndActionItemService.ApproveReassignActionPartyAsync(command);

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("approveRevisedDueDate")]
        [SwaggerOperation("approveRevisedDueDate")]
        public async Task<IHttpActionResult> ApproveRevisedDueDateAsync([FromBody] ApproveRevisedDueDateCommand command)
        {
            if (command == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            }

            var result = await _findingAndActionItemService.ApproveRevisedDueDateAsync(command);

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("cancelActionItem")]
        [SwaggerOperation(("cancelActionItem"))]
        public async Task<IHttpActionResult> CancelActionItemAsync([FromBody] CancelActionItemCommand command)
        {
            if (command == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            }

            var result = await _findingAndActionItemService.CancelActionItemAsync(command);

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("revertVerify")]
        [SwaggerOperation("RevertVerify")]
        public async Task<IHttpActionResult> RevertVerifyAsync([FromBody] RevertVerifyCommand command)
        {
            if (command == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var result = await _findingAndActionItemService.RevertVerifyAsync(command);

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("revertActionItemCancellation")]
        [SwaggerOperation("revertActionItemCancellation")]
        public async Task<IHttpActionResult> RevertActionItemCancellation([FromBody] RevertActionItemCancellationCommand command)
        {
            if (command == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var result = await _findingAndActionItemService.RevertActionItemCancellationAsync(command);

            return Ok(result);
        }

        #endregion
    }
}