using Petronas.Domain.Commands;
using Petronas.Domain.Commands.SampleCrud;
using Petronas.Domain.Services;
using Petronas.Domain.ViewModel.SampleCrud;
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
    public class SampleController : BaseController
    {
        private readonly ISampleCrudService _sampleCrudService;
        ///<Summary>
        /// 
        ///</Summary>
        public SampleController(ISampleCrudService service)
        {
            _sampleCrudService = service;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/sample")]
        [SwaggerOperation("CreateSample")]
        [SwaggerResponse(200, type: typeof(SampleCrudViewModel))]
        public async Task<IHttpActionResult> CreateSample([FromBody] SampleCrudCreateUpdateCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var sample = await _sampleCrudService.CreateAsync(body);

            return Ok(sample);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/sample/filter")]
        [SwaggerOperation("SearchSample")]
        [SwaggerResponse(200, type: typeof(SampleCrudViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no Sample was not found")]
        public async Task<IHttpActionResult> SearchSample([FromBody] SampleCrudSearchCommand filter)
        {

            var samples = await _sampleCrudService.SearchAsync(filter);

            if (samples == null)
            {
                return NotFound();
            }

            return Ok(samples);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("v1/sample/{id}")]
        [SwaggerOperation("GetSample")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Sample was not found")]
        public async Task<IHttpActionResult> GetSample(
            Guid id)
        {
            var cmd = new GetByIdCommand
            {
                Id = id
            };

            var sample = await _sampleCrudService.GetAsync(cmd);

            if (sample == null) return NotFound();

            return Ok(sample);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpDelete]
        [Route("v1/sample/{id}")]
        [SwaggerOperation("DeleteSample")]
        [SwaggerResponse(200, "Returns the number of Sample deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteSample(Guid id)
        {
            var cmd = new SampleDeleteByIdCommand
            {
                Id = id
            };

            var deleted = await _sampleCrudService.DeleteAsync(cmd);

            return Ok(deleted);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPut]
        [Route("v1/sample")]
        [SwaggerOperation("UpdateSample")]
        [SwaggerResponse(200, type: typeof(SampleCrudViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Sample was not found")]
        public async Task<IHttpActionResult> UpdateSample([FromBody] SampleCrudUpdateCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var sample = await _sampleCrudService.UpdateAsync(body);

            return Ok(sample);
        }
    }
}
