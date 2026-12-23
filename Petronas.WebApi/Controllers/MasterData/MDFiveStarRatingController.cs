using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData;
using Petronas.Domain.Services;
using Petronas.Domain.ViewModel;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.MasterData
{
    [RoutePrefix("v1/mdFiveStarRating")]
    public class MDFiveStarRatingController : BaseController
    {
        private readonly IMDFiveStarRatingService _mdFiveStarRatingService;
        ///<Summary>
        /// 
        ///</Summary>
        public MDFiveStarRatingController(IMDFiveStarRatingService service)
        {
            _mdFiveStarRatingService = service;
        }

        [HttpPost]
        [Route]
        [SwaggerOperation("CreateFiveStarRating")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> CreateFiveStarRating([FromBody] CreateMDFiveStarRatingCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var mdLocation = await _mdFiveStarRatingService.CreateAsync(body);

            return Ok(mdLocation);
        }

        [HttpPut]
        [Route]
        [SwaggerOperation("UpdateMDFiveStarRating")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> UpdateMDFiveStarRating([FromBody] UpdateMDFiveStarRatingCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var mdLocation = await _mdFiveStarRatingService.UpdateAsync(body);

            return Ok(mdLocation);
        }

        [HttpGet]
        [Route("{id}")]
        [SwaggerOperation("GetMDFiveStarRating")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the mdLocation was not found")]
        public async Task<IHttpActionResult> GetMDFiveStarRating(Guid id, [FromUri] bool includeInactive = true)
        {
            var cmd = new GetByIdCommand
            {
                Id = id,
                IncludeInactive = includeInactive
            };

            var mdLocation = await _mdFiveStarRatingService.GetByIdAsync(cmd);

            if (mdLocation == null)
            {
                return NotFound();
            }

            return Ok(mdLocation);
        }

        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchMDFiveStarRating")]
        [SwaggerResponse(200, type: typeof(MDFiveStarRatingViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no mdLocation was not found")]
        public async Task<IHttpActionResult> SearchFilterMDFiveStarRatings([FromBody] SearchMDFiveStarRatingCommand filter)
        {
            var mdLocations = await _mdFiveStarRatingService.SearchAsync(filter);

            if (mdLocations == null)
            {
                return NotFound();
            }

            return Ok(mdLocations);
        }

        [HttpDelete]
        [Route("{id}")]
        [SwaggerOperation("DeleteMDFiveStarRatingById")]
        [SwaggerResponse(200, "Returns the number of userProfile deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteMDFiveStarRatingById(Guid id)
        {
            var cmd = new DeleteMDFiveStarRatingByIdCommand
            {
                Id = id
            };

            var isSuccess = await _mdFiveStarRatingService.DeleteByIdAsync(cmd);

            if (!isSuccess)
            {
                return NotFound();
            }

            return Ok(true);
        }
    }
}
