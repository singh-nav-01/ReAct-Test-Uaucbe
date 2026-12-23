using Petronas.Domain.Commands;
using Petronas.Domain.Services;
using Petronas.Domain.ViewModel;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;

namespace Petronas.WebApi.Controllers.Anonymous
{
    ///<Summary>
    /// 
    ///</Summary>
    [RoutePrefix("v1/images")]
    public class ImagesController : BaseController
    {
        private readonly IImagesService _imagesService;

        ///<Summary>
        /// 
        ///</Summary>
        public ImagesController(IImagesService imagesService)
        {
            _imagesService = imagesService;
        }

        ///<Summary>
        /// 
        ///</Summary>
        [Route("preview/{tableName}/{id}/{fieldName}")]
        [HttpGet]
        [ResponseType(typeof(MemoryStream))]
        public async Task<HttpResponseMessage> PreviewAsync(string tableName, Guid id, string fieldName, int hourCache = 12)
        {
            try
            {
                if (string.IsNullOrEmpty(tableName) || string.IsNullOrEmpty(fieldName) || id == Guid.Empty)
                    throw new HttpResponseException(HttpStatusCode.NotFound);

                ImagesPreviewViewModel resData = await _imagesService.GetPreviewStreamAsync(new GetImagesPreviewCommand()
                {
                    TableName = tableName,
                    Id = id,
                    FieldName = fieldName,
                });

                if (resData == null)
                    throw new HttpResponseException(HttpStatusCode.NotFound);

                var response = new HttpResponseMessage(HttpStatusCode.OK);
                var cacheTime = TimeSpan.FromHours(hourCache);
                response.Headers.CacheControl = new CacheControlHeaderValue()
                {
                    MaxAge = cacheTime,
                    Public = true,
                };
                response.Content = new StreamContent(resData.Stream);
                response.Content.Headers.ContentType = new MediaTypeHeaderValue(resData.MimeType);
                response.Content.Headers.Expires = DateTime.UtcNow.Add(cacheTime);
                return response;
            }
            catch
            {
                return new HttpResponseMessage(HttpStatusCode.OK);
            }
        }
    }
}
