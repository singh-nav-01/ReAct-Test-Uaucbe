using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData;
using Petronas.Domain.Services;
using Petronas.Domain.ViewModel.MasterData;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.MasterData
{
    [RoutePrefix("v1/typeOfEmergencyResponse")]
    public class MDTypeOfEmergencyResponseController : BaseController
    {
        private readonly IMDTypeOfEmergencyResponseService _service;
        public MDTypeOfEmergencyResponseController(IMDTypeOfEmergencyResponseService service)
        {
            _service = service;
        }

        [HttpPost]
        [Route]
        [SwaggerOperation("createTypeOfEmergencyResponse")]
        public async Task<IHttpActionResult> CreateTypeOfEmergencyResponse([FromBody] CreateTypeOfEmergencyResponseCommand model)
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
        [SwaggerOperation("updateTypeOfEmergencyResponse")]
        public async Task<IHttpActionResult> UpdateTypeOfEmergencyResponse([FromBody] UpdateTypeOfEmergencyResponseCommand model)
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
        [SwaggerOperation("SearchTypeOfEmergencyResponse")]
        [SwaggerResponse(200, type: typeof(MDTypeOfEmergencyResponseViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no compulsory setting was not found")]
        public async Task<IHttpActionResult> SearchTypeOfEmergencyResponse([FromBody] SearchCommand filter)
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
        [SwaggerOperation("GetTypeOfEmergencyResponseById")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Compulsory Setting was not found")]
        public async Task<IHttpActionResult> GetTypeOfEmergencyResponseById(Guid id)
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
        [SwaggerOperation("DeleteTypeOfEmergencyResponseById")]
        [SwaggerResponse(200, "Returns the number of userProfile deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteTypeOfEmergencyResponseById(Guid id)
        {
            var cmd = new DeleteTypeOfEmergencyResponseByIdCommand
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
