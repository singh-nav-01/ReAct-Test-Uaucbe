using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Results
{
    ///<Summary>
    /// 
    ///</Summary>
    public class ChallengeResult : IHttpActionResult
    {
        #region Contructor
        ///<Summary>
        /// 
        ///</Summary>
        public ChallengeResult(string loginProvider, ApiController controller)
        {
            LoginProvider = loginProvider;
            Request = controller.Request;
        }

        #endregion
        ///<Summary>
        /// 
        ///</Summary>
        public string LoginProvider { get; set; }
        ///<Summary>
        /// 
        ///</Summary>
        public HttpRequestMessage Request { get; set; }
        ///<Summary>
        /// 
        ///</Summary>
        public Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
        {
            Request.GetOwinContext().Authentication.Challenge(LoginProvider);

            HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.Unauthorized);
            response.RequestMessage = Request;

            return Task.FromResult(response);
        }
    }
}
