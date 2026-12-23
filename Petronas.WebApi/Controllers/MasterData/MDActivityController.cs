using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.MDActivity;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.Common;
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
    [RoutePrefix("v1/mdActivity")]
    public class MDActivityController : BaseController
    {
        private readonly IActivityService _activityService;

        ///<Summary>
        /// 
        ///</Summary>
        public MDActivityController(IActivityService activityService)
        {
            this._activityService = activityService;
        }

        ///<Summary>
        /// Create
        ///</Summary>
        [HttpPost]
        [Route]
        [SwaggerOperation("CreateActivity")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> CreateActivity([FromBody] CreateUpdateActivityCommand cmd)
        {
            if (cmd == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var result = await _activityService.CreateUpdateActivityAsync(cmd);

            return Ok(result);
        }

        ///<Summary>
        /// Update
        ///</Summary>
        [HttpPut]
        [Route]
        [SwaggerOperation("UpdateActivity")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> UpdateActivity([FromBody] CreateUpdateActivityCommand cmd)
        {
            if (cmd == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var result = await _activityService.CreateUpdateActivityAsync(cmd);

            return Ok(result);
        }

        ///<Summary>
        /// Get
        ///</Summary>
        [HttpGet]
        [Route("{id}")]
        [SwaggerOperation("GetActivity")]
        [SwaggerResponse(200, type: typeof(MDActivityViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "No activity is found")]
        public async Task<IHttpActionResult> GetActivity(Guid id)
        {
            var cmd = new GetByIdCommand
            {
                Id = id,
            };

            var result = await _activityService.GetAsync(cmd);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }
        ///<Summary>
        /// Search
        ///</Summary>
        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchActivity")]
        [SwaggerResponse(200, type: typeof(MDActivityViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no CheckList was not found")]
        public async Task<IHttpActionResult> SearchActivity([FromBody] SearchCommand filter)
        {

            var result = await _activityService.SearchAsync(filter);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        ///<Summary>
        /// Trigger add Others
        ///</Summary>
        [HttpPost]
        [Route("triggerAddOthersActivity")]
        [SwaggerOperation("TriggerAddOthersActivity")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> TriggerAddOthersActivity([FromBody] TriggerAddOthersActivityCommand cmd)
        {
            if (cmd == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var result = await _activityService.TriggerAddOthersActivityAsync(cmd);

            return Ok(result);
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("getAllActivitiesByEnterpriseId")]
        [SwaggerOperation("getAllActivitiesByEnterpriseId")]
        [SwaggerResponse(200, type: typeof(KeyValueViewModel))]
        public async Task<IHttpActionResult> GetAllActivitiesByEnterpriseId(Guid enterpriseId)
        {
            var command = new GetAllActivitiesByEnterpriseIdCommand
            {
                EnterpriseId = enterpriseId
            };
            var result = await _activityService.GetAllActivitiesByEnterpriseId(command);

            return Ok(result);
        }
    }
}