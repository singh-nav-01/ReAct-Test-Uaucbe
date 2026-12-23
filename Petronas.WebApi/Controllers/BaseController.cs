using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Results;

namespace Petronas.WebApi.Controllers
{
    ///<Summary>
    /// 
    ///</Summary>
    [System.Web.Http.Authorize]
    public abstract class BaseController : ApiController
    {
        ///<Summary>
        /// 
        ///</Summary>
        protected virtual IHttpActionResult UnsupportedMediaType()
        {
            return new StatusCodeResult(HttpStatusCode.UnsupportedMediaType, this);
        }
        ///<Summary>
        /// 
        ///</Summary>
        protected virtual IHttpActionResult UnsupportedMediaType(string reason)
        {
            var result = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.UnsupportedMediaType,
                ReasonPhrase = reason,
            };

            return ResponseMessage(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        protected virtual IHttpActionResult NoContent()
        {
            return new StatusCodeResult(HttpStatusCode.NoContent, this);
        }
        ///<Summary>
        /// 
        ///</Summary>
        protected virtual IHttpActionResult NoContent(string reason)
        {
            var result = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.NoContent,
                ReasonPhrase = reason,
            };

            return ResponseMessage(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        protected virtual IHttpActionResult Forbidden()
        {
            return new StatusCodeResult(HttpStatusCode.Forbidden, this);
        }
        ///<Summary>
        /// 
        ///</Summary>
        protected virtual IHttpActionResult Forbidden(string reason)
        {
            var result = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.Forbidden,
                ReasonPhrase = reason,
            };

            return ResponseMessage(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        protected virtual IHttpActionResult NotFound(string reason)
        {
            var result = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.NotFound,
                ReasonPhrase = reason,
            };

            return ResponseMessage(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        protected virtual IHttpActionResult Conflict(string reason)
        {
            var result = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.Conflict,
                ReasonPhrase = reason,
            };

            return ResponseMessage(result);
        }

    }
}
