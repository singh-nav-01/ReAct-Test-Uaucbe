using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Swashbuckle.Swagger;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Description;

namespace Petronas.WebApi.Filters
{
    /// <summary>
    /// Define operation for swagger UI
    /// </summary>
    public class AuthTokenOperation : IDocumentFilter
    {
        ///<Summary>
        /// 
        ///</Summary>
        public void Apply(SwaggerDocument swaggerDoc, SchemaRegistry schemaRegistry, IApiExplorer apiExplorer)
        {
            var clientId = CommonHelper.GetAppSetting(Constant.Configuration.ClientId);

            var pathToken = new PathItem
            {
                post = new Operation
                {
                    tags = new List<string> { "Auth" },
                    consumes = new List<string>
                    {
                        "application/x-www-form-urlencoded"
                    },
                    parameters = new List<Parameter> {
                        new Parameter
                        {
                            type = "string",
                            name = "client_id",
                            required = true,
                            @default = clientId,
                            @in = "formData"
                        },
                        new Parameter
                        {
                            type = "string",
                            name = "grant_type",
                            required = true,
                            @default = "password",
                            @in = "formData"
                        },
                        new Parameter
                        {
                            type = "string",
                            name = "username",
                            required = false,
                            @default = Constant.UserName.SystemAdmin,
                            @in = "formData"
                        },
                        new Parameter
                        {
                            type = "string",
                            name = "password",
                            @default = "Test@123",
                            required = false,
                            @in = "formData"
                        }
                        //,
                        //new Parameter
                        //{
                        //    type = "string",
                        //    name = "opuId",
                        //    required = false,
                        //    @in = "formData"
                        //}
                    }
                }
            };

            //order path by name
            var paths = swaggerDoc.paths.OrderBy(e => e.Key).ToList();

            //insert Token path at the beginning
            paths.Insert(0, new KeyValuePair<string, PathItem>("/api/v1/token", pathToken));

            //update path
            swaggerDoc.paths = paths.ToDictionary(e => e.Key, e => e.Value);
        }
    }
}