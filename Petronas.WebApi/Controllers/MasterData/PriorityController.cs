using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.Priority;
using Petronas.Domain.Services;
using Petronas.Domain.ViewModel.MasterData;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.MasterData
{
    /// <summary>
    /// Controller which handles operations related to priorities.
    /// </summary>
    [RoutePrefix("v1/priority")]
    public class PriorityController : BaseController
    {
        #region Properties

        private readonly IPriorityService _priorityService;

        #endregion

        #region Constructor

        /// <summary>
        ///     Initialize controller with injectors.
        /// </summary>
        /// <param name="priorityService"></param>
        public PriorityController(IPriorityService priorityService)
        {
            _priorityService = priorityService;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Search for priorities using specific conditions.
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchPriorities")]
        [SwaggerResponse(200, type: typeof(PaginatedResult<PriorityViewModel>))]
        public async Task<IHttpActionResult> Search([FromBody] SearchCommand filter)
        {
            var result = await _priorityService.SearchAsync(filter);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Find priority by using its id.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="includeInactive"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("{id}")]
        [SwaggerOperation("GetPriorityById")]
        [SwaggerResponse(HttpStatusCode.NotFound, "No priority is found")]
        public async Task<IHttpActionResult> Get(Guid id, [FromUri] bool includeInactive = true)
        {
            var cmd = new GetByIdCommand
            {
                Id = id,
                IncludeInactive = includeInactive
            };

            var result = await _priorityService.GetAsync(cmd);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [Route]
        [SwaggerOperation("CreatePriority")]
        public async Task<IHttpActionResult> Create([FromBody] CreatePriorityCommand model)
        {
            if (model == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var isSuccess = await _priorityService.AddAsync(model);

            return Ok(isSuccess);
        }

        /// <summary>
        /// Search and update a specific priority item.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPut]
        [Route]
        [SwaggerOperation("UpdatePriority")]
        public async Task<IHttpActionResult> Update([FromBody] UpdatePriorityCommand model)
        {
            if (model == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var isSuccess = await _priorityService.UpdateAsync(model);

            return Ok(isSuccess);
        }

        /// <summary>
        /// Search and delete priority by searching for its id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("{id}")]
        [SwaggerOperation("DeletePriorityById")]
        [SwaggerResponse(200, "Priority has been deleted successfully.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "Cannot find any priority")]
        public async Task<IHttpActionResult> DeleteById(Guid id)
        {
            var cmd = new DeletePriorityByIdCommand
            {
                Id = id
            };

            var isSuccess = await _priorityService.DeletePriorityAsync(cmd);

            if (!isSuccess)
            {
                return NotFound();
            }

            return Ok(true);
        }

        #endregion
    }
}