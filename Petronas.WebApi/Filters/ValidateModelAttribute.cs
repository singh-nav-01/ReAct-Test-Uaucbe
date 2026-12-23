using Petronas.Core.Helpers;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace Petronas.WebApi.Filters
{
    ///<Summary>
    /// 
    ///</Summary>
    //this filter will enforce validation on all models
    public class ValidateModelAttribute : ActionFilterAttribute
    {
        ///<Summary>
        /// 
        ///</Summary>
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            LoggerHelper.WriteLog($"Execute Action {actionContext.ActionDescriptor.ActionName} in {actionContext.ActionDescriptor.ControllerDescriptor.ControllerName}");
            if (!actionContext.ModelState.IsValid)
            {
                var msg = string.Empty;
                if (actionContext.ModelState != null && actionContext.ModelState.Values != null)
                {
                    foreach (var key in actionContext.ModelState.Values)
                    {
                        if (key.Errors != null)
                        {
                            msg += HttpUtility.HtmlEncode(string.Join(",", key.Errors.Select(t => t.ErrorMessage)));
                        }
                    }
                }
                actionContext.Response = actionContext.Request.CreateErrorResponse(HttpStatusCode.BadRequest, msg);
            }
        }
    }
}
