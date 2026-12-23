using Swashbuckle.Swagger;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Description;
using System.Web.Http.Filters;

namespace Petronas.WebApi.Filters
{
    /// <summary>
    /// Define operation for swagger UI
    /// </summary>
    public class AccessTokenHeaderParameterOperationFilter : IOperationFilter
    {
        /// <summary>
        /// Override Apply method of OperationFilter
        /// </summary>
        /// <param name="operation"></param>
        /// <param name="schemaRegistry"></param>
        /// <param name="apiDescription"></param>
        public void Apply(Operation operation, SchemaRegistry schemaRegistry, ApiDescription apiDescription)
        {
            var filterPipeline = apiDescription.ActionDescriptor.GetFilterPipeline();
            var isAuthorized = filterPipeline
                                             .Select(filterInfo => filterInfo.Instance)
                                             .Any(filter => filter is IAuthorizationFilter);

            var allowAnonymous = apiDescription.ActionDescriptor.GetCustomAttributes<AllowAnonymousAttribute>().Any();

            if (operation.parameters == null)
                operation.parameters = new List<Parameter>();

            if (isAuthorized && !allowAnonymous)
            {
                operation.parameters.Add(new Parameter
                {
                    name = "Authorization",
                    @in = "header",
                    @default = "Bearer ",
                    description = "access token",
                    required = true,
                    type = "string"
                });
            }
        }
    }
}