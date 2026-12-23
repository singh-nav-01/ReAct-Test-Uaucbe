using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.MasterData
{
    ///<Summary>
    /// 
    ///</Summary>
    [RoutePrefix("v1/mdZetoAnalytic")]
    public class MDZetoAnalyticController : BaseController
    {
        private readonly IMDZetoAnalyticService _zetoAnalyticService;

        #region Constructor
        ///<Summary>
        /// 
        ///</Summary>
        public MDZetoAnalyticController(IMDZetoAnalyticService zetoAnalyticService)
        {
            _zetoAnalyticService = zetoAnalyticService;
        }

        #endregion
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("GetDataTable/filter")]
        [SwaggerOperation("SearchZetoPaging")]
        [SwaggerResponse(200, type: typeof(PaginatedResult<UaucAnalyticZetoItemViewModel>))]
        public async Task<IHttpActionResult> SearchUAUCAnalyticZetoPaging([FromBody] SearchUaucAnalyticZetoCommand command)
        {
            var lstUauc = await _zetoAnalyticService.SearchUAUCAnalyticZetoAsync(command);

            if (lstUauc == null)
            {
                return NotFound();
            }

            return Ok(lstUauc);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("{id}")]
        [SwaggerOperation("GetZetoById")]
        [SwaggerResponse(200, type: typeof(UaucAnalyticZetoItemViewModel))]
        public async Task<IHttpActionResult> GetZetoById([FromUri] Guid id)
        {
            var cmd = new GetZetoByIdCommand
            {
                Id = id
            };

            var item = await _zetoAnalyticService.GetByIdAsync(cmd);

            if (item == null)
            {
                return NotFound();
            }

            return Ok(item);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPut]
        [Route]
        [SwaggerOperation("UpdateZeto")]
        public async Task<IHttpActionResult> UpdateZeto([FromBody] UpdateZetoCommand command)
        {
            if (command == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var isSuccess = await _zetoAnalyticService.UpdateAsync(command);

            return Ok(isSuccess);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpDelete]
        [Route("{id}")]
        [SwaggerOperation("DeleteZetoById")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> DeleteZetoById([FromUri] Guid id)
        {
            var cmd = new DeleteZetoByIdCommand
            {
                Id = id
            };

            var item = await _zetoAnalyticService.DeleteByIdAsync(cmd);

            return Ok(item);
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("getAllZetoViolation")]
        [SwaggerOperation("getAllZetoViolation")]
        [SwaggerResponse(200, type: typeof(List<UaucAnalyticZetoItemViewModel>))]
        public async Task<IHttpActionResult> GetAllZetoViolation()
        {
            var lstUauc = await _zetoAnalyticService.GetAllZetoViolation(new GetAllZetoViolationCommand());

            if (lstUauc == null)
            {
                return NotFound();
            }

            return Ok(lstUauc);
        }
    }
}
