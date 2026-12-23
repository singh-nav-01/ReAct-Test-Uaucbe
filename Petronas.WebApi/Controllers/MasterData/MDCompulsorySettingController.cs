using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.CompulsorySetting;
using Petronas.Domain.Services;
using Petronas.Domain.ViewModel.MasterData.CompulsorySetting;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.MasterData
{
    [RoutePrefix("v1/compulsorySetting")]
    public class MDCompulsorySettingController : BaseController
    {
        private readonly IMDCompulsorySettingService _service;
        public MDCompulsorySettingController(IMDCompulsorySettingService service)
        {
            _service = service;
        }

        [HttpPost]
        [Route]
        [SwaggerOperation("createCompulsorySetting")]
        public async Task<IHttpActionResult> CreateCompulsorySetting([FromBody] CreateCompulsorySettingCommand model)
        {
            if (model == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var isSuccess = await _service.CreateAsync(model);

            return Ok(isSuccess);
        }

        [HttpPut]
        [Route]
        [SwaggerOperation("updateCompulsorySetting")]
        public async Task<IHttpActionResult> UpdateCompulsorySetting([FromBody] UpdateCompulsorySettingCommand model)
        {
            if (model == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var isSuccess = await _service.UpdateAsync(model);

            return Ok(isSuccess);
        }

        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchCompulsorySetting")]
        [SwaggerResponse(200, type: typeof(MDCompulsorySettingViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no compulsory setting was not found")]
        public async Task<IHttpActionResult> SearchCompulsorySetting([FromBody] SearchCommand filter)
        {
            var result = await _service.SearchAsync(filter);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpGet]
        [Route("{id}")]
        [SwaggerOperation("GetCompulsorySettingById")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Compulsory Setting was not found")]
        public async Task<IHttpActionResult> GetCompulsorySettingById(Guid id)
        {
            var cmd = new GetByIdCommand
            {
                Id = id,
            };

            var result = await _service.GetByIdAsync(cmd);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpDelete]
        [Route("{id}")]
        [SwaggerOperation("DeleteCompulsorySettingById")]
        [SwaggerResponse(200, "Returns the number of userProfile deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteCompulsorySettingById(Guid id)
        {
            var cmd = new DeleteCompulsorySettingByIdCommand
            {
                Id = id
            };

            var isSuccess = await _service.DeleteByIdAsync(cmd);

            if (!isSuccess)
            {
                return NotFound();
            }

            return Ok(true);
        }
    }
}
