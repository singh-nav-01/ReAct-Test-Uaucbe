using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.MasterData;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.MasterData
{
    [RoutePrefix("v1/company")]
    public class MdCompanyController : BaseController
    {
        private readonly IMDCompanyService _service;
        public MdCompanyController(IMDCompanyService service)
        {
            _service = service;
        }

        [HttpPost]
        [Route]
        [SwaggerOperation("createCompany")]
        public async Task<IHttpActionResult> CreateCompany([FromBody] CreateMdCompanyCommand model)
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
        [SwaggerOperation("updateCompany")]
        public async Task<IHttpActionResult> UpdateCompany([FromBody] UpdateMdCompanyCommand model)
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
        [SwaggerOperation("SearchCompany")]
        [SwaggerResponse(200, type: typeof(MdCompanyViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no compulsory setting was not found")]
        public async Task<IHttpActionResult> SearchCompany([FromBody] SearchCommand filter)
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
        [SwaggerOperation("GetCompanyById")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Compulsory Setting was not found")]
        public async Task<IHttpActionResult> GetCompanyById(Guid id)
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
        [SwaggerOperation("DeleteCompanyById")]
        [SwaggerResponse(200, "Returns the number of userProfile deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteCompanyById(Guid id)
        {
            var cmd = new DeleteMdCompanyByIdCommand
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