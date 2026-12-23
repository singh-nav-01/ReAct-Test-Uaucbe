using Petronas.Core.Common;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.RootCause;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.MasterData;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.MasterData
{
    ///<Summary>
    /// 
    ///</Summary>
    [RoutePrefix("v1/rootcauses")]
    public class RootCauseController : BaseController
    {
        private readonly IRootCauseService _service;
        ///<Summary>
        /// 
        ///</Summary>
        public RootCauseController(IRootCauseService service)
        {
            _service = service;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("getRootCause")]
        [SwaggerOperation("GetRootCause")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the RootCause was not found")]
        public async Task<IHttpActionResult> GetRootCauseAsync([FromUri] string type = "", [FromUri] string isActive = Constant.STATUS_ALL)
        {
            var cmd = new GetRootCauseCommand
            {
                Name = type,
                IsActive = isActive
            };

            var result = await _service.GetRootCauseAsync(cmd);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("{id}")]
        [SwaggerOperation("GetRootCauseById")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the RootCause was not found")]
        public async Task<IHttpActionResult> GetRootCauseByIdAsync([FromUri] Guid Id)
        {
            var cmd = new GetRootCauseCommand
            {
                RootCauseId = Id
            };

            var result = await _service.GetRootCauseAsync(cmd);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchRootCause")]
        [SwaggerResponse(200, type: typeof(RootCauseModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the RootCause was not found")]
        public async Task<IHttpActionResult> SearchFilter([FromBody] SearchCommand filter)
        {
            var rootCauses = await _service.SearchAsync(filter);

            if (rootCauses == null)
            {
                return NotFound();
            }

            return Ok(rootCauses);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("createRootCause")]
        [SwaggerOperation("CreateRootCause")]
        [SwaggerResponse(200, type: typeof(RootCauseModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the RootCause was not found")]
        public async Task<IHttpActionResult> CreateRootCauseAsync([FromBody] RootCauseModel model)
        {
            var result = await _service.CreateUpdateRootCauseAsync(model);

            if (result == false)
            {
                return NotFound();
            }

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPut]
        [Route("updateRootCause")]
        [SwaggerOperation("UpdateRootCause")]
        [SwaggerResponse(200, type: typeof(RootCauseModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the RootCause was not found")]
        public async Task<IHttpActionResult> UpdateRootCauseAsync([FromBody] RootCauseModel model)
        {
            var result = await _service.CreateUpdateRootCauseAsync(model);

            if (result == false)
            {
                return NotFound();
            }

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpDelete]
        [Route("{id}")]
        [SwaggerOperation("DeleteRootCause")]
        [SwaggerResponse(200, "Returns the number of RootCause deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteRootCause(Guid id)
        {
            var cmd = new DeleteRootCauseByIdCommand
            {
                Id = id
            };

            var deleted = await _service.DeleteAsync(cmd);

            return Ok(deleted);
        }
    }
}