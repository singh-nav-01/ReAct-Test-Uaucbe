using Petronas.Core.Command;
using Petronas.Domain.Commands;
using Petronas.Domain.Services;
using Petronas.Domain.ViewModel;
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
    public class CrudBaseController<TViewModel, TCreateCommand, TUpdateCommand, TSearchCommand> : BaseController
        where TViewModel : BaseViewModelWithoutDataContract
        where TCreateCommand : ICommand
        where TUpdateCommand : ICommand
        where TSearchCommand : ICommand
    {
        protected readonly ICrudServiceBase<TViewModel, TCreateCommand, TUpdateCommand, TSearchCommand> _service;
        ///<Summary>
        /// 
        ///</Summary>
        public CrudBaseController(ICrudServiceBase<TViewModel, TCreateCommand, TUpdateCommand, TSearchCommand> service)
        {
            _service = service;
        }

        /// <summary>
        /// Create item
        /// </summary>
        /// <param name="cmd"></param>
        /// <response code="200">successful operation</response>
        [HttpPost]
        [Route]
        [SwaggerOperation("CreateItem")]
        //   [SwaggerResponse(200, type: typeof(ViewModel))]
        public async Task<IHttpActionResult> CreateItem([FromBody] TCreateCommand cmd)
        {
            if (cmd == null)
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            var assurancePlan = await _service.CreateAsync(cmd);

            return Ok(assurancePlan);
        }

        /// <summary>
        /// Search Filter
        /// </summary>
        /// <param name="filter"></param>
        /// <response code="200">successful operation</response>
        /// <response code="404">No item found</response>
        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchFilter")]
        // [SwaggerResponse(200, type: typeof(TViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no Item was not found")]
        public async Task<IHttpActionResult> SearchFilter([FromBody] TSearchCommand filter)
        {
            var result = await _service.SearchAsync(filter);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Get an item by Id
        /// </summary>
        /// <param name="id">The id of the item that needs to be retrieved</param>
        /// <param name="includeInactive">Only admin can view inactive Items</param>
        /// <response code="404">Cluster not found</response>
        [HttpGet]
        [Route("{id}")]
        [SwaggerOperation("GetItemById")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the item was not found")]
        public async Task<IHttpActionResult> GetItemById(Guid id,
            [FromUri] bool includeInactive = false)
        {
            var cmd = new GetByIdCommand
            {
                Id = id,
                IncludeInactive = includeInactive
            };

            var result = await _service.GetAsync(cmd);

            if (result == null) return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Delete an item by id
        /// </summary> 
        /// <response code="404">No field were found</response>
        [HttpDelete]
        [Route("{id}")]
        [SwaggerOperation("DeleteItem")]
        [SwaggerResponse(200, "Returns the number of item deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteItem(Guid id)
        {
            var cmd = new DeleteByIdCommand
            {
                Id = id
            };

            var deleted = await _service.DeleteAsync(cmd);

            if (deleted == null)
                return NotFound();

            return Ok(deleted);
        }

        /// <summary>
        /// Update an item
        /// </summary>
        /// <response code="404">item not found</response>
        [HttpPut]
        [Route]
        [SwaggerOperation("UpdateItem")]
        //[SwaggerResponse(200, type: typeof(TViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the user role was not found")]
        public async Task<IHttpActionResult> UpdateItem([FromBody] TUpdateCommand cmd)
        {
            if (cmd == null)
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            var result = await _service.UpdateAsync(cmd);

            if (result == null)
                return NotFound();

            return Ok(result);
        }
    }
}