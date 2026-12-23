using Petronas.Domain.Commands;
using Petronas.Domain.Services.MasterData;
using Swashbuckle.Swagger.Annotations;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.MasterData
{
    ///<Summary>
    /// 
    ///</Summary>
    [RoutePrefix("v1/qualityCheckingCriteria")]
    public class QualityCheckingCriteriaController : BaseController
    {
        private readonly IQualityCheckingCriteriaService _qualityCheckingCriteriaService;
        ///<Summary>
        /// 
        ///</Summary>
        public QualityCheckingCriteriaController(IQualityCheckingCriteriaService qualityCheckingCriteriaService)
        {
            _qualityCheckingCriteriaService = qualityCheckingCriteriaService;
        }

        /// <summary>
        /// Update a MDEnterprise
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <response code="404">userRole not found</response>
        [HttpPut]
        [Route("")]
        [SwaggerOperation("update Quality Checking Criteria")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> UpdateAsync([FromBody] UpdateQualityCheckingCriteriaCommand request)
        {
            if (request == null)
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            var result = await _qualityCheckingCriteriaService.UpdateAsync(request);
            if (!result)
                return NotFound();

            return Ok(true);
        }
    }
}