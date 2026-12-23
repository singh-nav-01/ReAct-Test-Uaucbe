using Petronas.Domain.Commands;
using Petronas.Domain.Services.MasterData;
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
    [RoutePrefix("v1/analyticTooltip")]
    public class AnalyticTooltipController : BaseController
    {
        private readonly IAnalyticTooltipService _service;

        ///<Summary>
        /// 
        ///</Summary>
        public AnalyticTooltipController(IAnalyticTooltipService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get Analytic Tooltip's detail by ID
        /// </summary>
        [HttpGet]
        [Route("{id}")]
        [SwaggerOperation("GetAnalyticTooltipDetail")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Analytic Tooltip was not found")]
        public async Task<IHttpActionResult> GetMenuDetail(Guid id)
        {
            var command = new GetByIdCommand
            {
                Id = id
            };

            var result = await _service.GetAsync(command);
            if (result == null) return NotFound();
            return Ok(result);
        }

        /// <summary>
        /// Get all node in Menu tree
        /// </summary>
        [HttpGet]
        [Route("GetTree")]
        [SwaggerOperation("GetAnalyticTooltipTree")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the AnalyticTooltip was not found")]
        public async Task<IHttpActionResult> GetAll()
        {
            var command = new GetAnalyticTooltipTreeCommand();
            var result = await _service.GetTreeAsync(command);
            if (result == null) return NotFound();
            return Ok(result);
        }

        /// <summary>
        /// Create Analytic Tooltip Node
        /// </summary>
        [HttpPost]
        [Route]
        [SwaggerOperation("CreateAnalyticTooltip")]
        public async Task<IHttpActionResult> Create([FromBody] CreateAnalyticTooltipCommand command)
        {
            if (command == null)
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            var result = await _service.CreateAsync(command);
            return Ok(result);
        }

        /// <summary>
        /// Update Analytic Tooltip
        /// </summary>
        [HttpPut]
        [Route]
        [SwaggerOperation("UpdateAnalyticTooltip")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Analytic Tooltip role was not found")]
        public async Task<IHttpActionResult> Update([FromBody] UpdateAnalyticTooltipCommand command)
        {
            if (command == null)
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            var result = await _service.UpdateAsync(command);
            if (!result)
                return NotFound();
            return Ok(result);
        }

        /// <summary>
        /// Delete Analytic Tooltip
        /// </summary>
        [HttpDelete]
        [Route("{id}")]
        [SwaggerOperation("DeleteAnalyticTooltip")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> Delete(Guid id)
        {
            var command = new DeleteAnalyticTooltipCommand
            {
                Id = id
            };

            var result = await _service.DeleteByIdAsync(command);
            return Ok(result);
        }
    }
}