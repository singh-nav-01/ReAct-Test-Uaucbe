using Swashbuckle.Swagger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Http.Description;

namespace Petronas.WebApi.Filters
{
    ///<Summary>
    /// 
    ///</Summary>
    //this is actually a Swagger Filter, not Web API Filter
    //http://wmpratt.com/part-ii-swagger-and-asp-net-web-api-enabling-oauth2/
    public class AssignOAuth2SecurityRequirements : IOperationFilter
    {
        ///<Summary>
        /// 
        ///</Summary>
        public void Apply(Operation operation, SchemaRegistry schemaRegistry, ApiDescription apiDescription)
        {
            // Determine if the operation has the PetronasAuthorizations attribute
            if (!PetronasAuthorizationAttributeFound(apiDescription))
            {
                return;
            }

            if (operation.security == null)
            {
                operation.security = new List<IDictionary<string, IEnumerable<string>>>();
            }

            var requiredScopes = new List<string>
            {
                "openid",
                "profile",
                "iap",
                "petronas",
                "searah"
            };

            var currentOperationScope = TranslateHttpMethodToScope(apiDescription.HttpMethod);  //deduce scope by API Verb, GET is read, PUT is update, etc..
            requiredScopes.Add(currentOperationScope);

            var oAuthRequirements = new Dictionary<string, IEnumerable<string>>
            {
                { "oauth2", requiredScopes }
            };

            operation.security.Add(oAuthRequirements);
        }

        private static bool PetronasAuthorizationAttributeFound(ApiDescription apiDescription)
        {
            var action = apiDescription.ActionDescriptor;
            var controller = action.ControllerDescriptor;

            //check whether this action has PetronasAuthorizationAttribute
            var petronasAuthorizationAttribute = controller
                .GetCustomAttributes<PetronasAuthorizationAttribute>()
                .SingleOrDefault();

            //not found on Controller, look in Action next
            if (petronasAuthorizationAttribute == null)
            {
                petronasAuthorizationAttribute = action
                    .GetCustomAttributes<PetronasAuthorizationAttribute>()
                    .SingleOrDefault();
            }

            return petronasAuthorizationAttribute != null;
        }

        private string TranslateHttpMethodToScope(HttpMethod httpMethod)
        {
            switch (httpMethod.Method)
            {
                case "GET":
                    return "read";
                case "PUT":
                    return "update";
                case "POST":
                    return "create";
                case "DELETE":
                    return "delete";
                default:
                    throw new Exception($"Unsupported http method: '{httpMethod.Method}'");
            }
        }
    }
}
