using Microsoft.Owin.Security.OAuth;
using System.Threading.Tasks;

namespace Petronas.WebApi.Filters
{
    ///<Summary>
    /// 
    ///</Summary>
    public class AzureAdBearerAuthenticationProvider : OAuthBearerAuthenticationProvider
    {
        ///<Summary>
        /// 
        ///</Summary>
        public override Task RequestToken(OAuthRequestTokenContext context)
        {
            return base.RequestToken(context);
        }
        ///<Summary>
        /// 
        ///</Summary>
        public override Task ValidateIdentity(OAuthValidateIdentityContext context)
        {
            return base.ValidateIdentity(context);
        }
    }
}