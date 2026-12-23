using System.Collections.Generic;
using System.Web.Http.Controllers;
using System.Web.Http.Routing;

namespace Petronas.WebApi
{
    ///<Summary>
    /// 
    ///</Summary>
    public class WebApiCustomDirectRouteProvider : DefaultDirectRouteProvider
    {
        private readonly string _centralizedPrefix;
        ///<Summary>
        /// 
        ///</Summary>
        protected override IReadOnlyList<IDirectRouteFactory> GetActionRouteFactories(HttpActionDescriptor actionDescriptor)
        {
            //actionDescriptor
            // inherit route attributes decorated on base class controller's actions
            return actionDescriptor.GetCustomAttributes<IDirectRouteFactory>(inherit: true);
        }
        ///<Summary>
        /// 
        ///</Summary>
        public WebApiCustomDirectRouteProvider(string centralizedPrefix)
        {
            _centralizedPrefix = centralizedPrefix;
        }
        ///<Summary>
        /// 
        ///</Summary>
        protected override string GetRoutePrefix(HttpControllerDescriptor controllerDescriptor)
        {
            var existingPrefix = base.GetRoutePrefix(controllerDescriptor);
            if (existingPrefix == null) return _centralizedPrefix;

            return string.Format("{0}/{1}", _centralizedPrefix, existingPrefix);
        }

    }
}