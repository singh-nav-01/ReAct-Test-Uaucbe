using Petronas.Domain.Commands.InsightDashboard.Favorite;
using Petronas.Domain.Services.InsightDashboard;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.InsightDashboard
{
    public class FavoriteController : BaseController
    {
        private readonly IFavoriteService _favoriteService;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="feedbackService"></param>
        public FavoriteController(IFavoriteService feedbackService)
        {
            _favoriteService = feedbackService;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("v1/favorite")]
        public async Task<IHttpActionResult> CreateAsync(FavoriteCreateCommand command)
        {
            var result = await _favoriteService.CreateAsync(command);
            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpDelete]
        [Route("v1/favorite/{id}")]
        [SwaggerOperation("DeleteSample")]
        public async Task<IHttpActionResult> DeleteAsync(Guid id)
        {
            var cmd = new FavoriteDeleteByIdCommand
            {
                FavoriteId = id
            };

            var deleted = await _favoriteService.DeleteAsync(cmd);

            return Ok(deleted);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("v1/favorite/getListFavorite")]
        [SwaggerOperation("getListFavorite")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Sample was not found")]
        public async Task<IHttpActionResult> GetNotificationFeedback()
        {
            var result = await _favoriteService.GetListFavoriteAsync(new GetListFavoriteCommand());

            return Ok(result);
        }
    }
}