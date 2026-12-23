using Petronas.Core.Common;
using Petronas.Core.Model;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Http.Controllers;
using AuthorizeAttribute = System.Web.Http.AuthorizeAttribute;

namespace Petronas.WebApi.Filters
{
    ///<Summary>
    /// 
    ///</Summary>
    public class AuthorizationAttribute : AuthorizeAttribute
    {    ///<Summary>
         /// 
         ///</Summary>
        public string Rights { get; set; }
        ///<Summary>
        /// 
        ///</Summary>
        public override void OnAuthorization(HttpActionContext actionContext)
        {
            //var attributes = new List<object>(actionContext.ActionDescriptor.GetCustomAttributes<AuthorizeAttribute>());

            //var currentUser = GetCurrentUserFormOwin();

            //var currentUserRoles = currentUser.ListUserRoleIds.ToList();
            //var roleAccessRights = GlobalStaticCache.RoleAccessRightMappings.Where(x => currentUserRoles.Contains(x.RoleId)).ToList();
            //var listAccesRightsId = roleAccessRights.Select(x => x.MDAccessRightId).Distinct().ToList();
            //var currentUserAccessRights = GlobalStaticCache.ListAccessRight.Where(x => listAccesRightsId.Contains(x.Id)).ToList();

            //// Check all authorzation attributes
            //foreach (var attribute in attributes)
            //{
            //    var authAttribute = attribute as AuthorizationAttribute;
            //    if (authAttribute != null)
            //    {
            //        var rights = authAttribute.Rights;

            //        var rightList = rights.Split(',').ToList();

            //        if (!(!string.IsNullOrEmpty(rights) && currentUserAccessRights.Any(x=> rightList.Contains(x.Name))))
            //        {
            //            //Return error message
            //            throw new ArgumentException(Constant.ErrorFromServer + Constant.UAUCErrorMessage);
            //            actionContext.Response = new HttpResponseMessage(HttpStatusCode.Forbidden);
            //            break;
            //        }
            //    }
            //}

            base.OnAuthorization(actionContext);
        }

        private static UserInformationClaimModel GetCurrentUserFormOwin()
        {
            var owinContext = HttpContext.Current.GetOwinContext();

            var userInformation = owinContext.Authentication.User.Claims
                .Where(m => m.Type == Constant.UserClaimType.UserInformation)
                .Select(m => m.Value)
                .FirstOrDefault();

            return Newtonsoft.Json.JsonConvert.DeserializeObject<UserInformationClaimModel>(userInformation);
        }
    }
}