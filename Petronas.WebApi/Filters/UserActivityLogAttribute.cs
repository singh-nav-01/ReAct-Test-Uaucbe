using Autofac.Integration.WebApi;
using Petronas.Core.Helpers;
using Petronas.Domain.Services;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace Petronas.WebApi.Filters
{
    ///<Summary>
    /// 
    ///</Summary>
    //this filter will enforce validation on all models
    public class UserActivityLogAttribute : IAutofacActionFilter
    {
        private readonly IUserService _userService;
        public UserActivityLogAttribute(IUserService userService)
        {
            _userService = userService;
        }

        public async Task OnActionExecutedAsync(HttpActionExecutedContext actionExecutedContext, CancellationToken cancellationToken)
        {
        }

        ///<Summary>
        /// 
        ///</Summary>
        public async Task OnActionExecutingAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
        {
            try
            {
                await _userService.UpdateUserLastActiveDate();
            }
            catch (Exception ex)
            {
                LoggerHelper.WriteError(ex);
            }

        }
    }
}
