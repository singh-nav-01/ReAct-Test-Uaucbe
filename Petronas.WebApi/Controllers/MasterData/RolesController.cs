using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Role;
using Petronas.Domain.Services;
using Petronas.Domain.ViewModel;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.MasterData
{
    ///<Summary>
    /// 
    ///</Summary>
    [RoutePrefix("v1/roles")]
    public class RolesController : BaseController
    {
        private readonly IRoleService _roleService;
        ///<Summary>
        /// 
        ///</Summary>
        public RolesController(IRoleService service)
        {
            _roleService = service;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route]
        [SwaggerOperation("SearchAllRoles")]
        [SwaggerResponse(200, type: typeof(PaginatedResult<RoleViewModel>))]
        public async Task<IHttpActionResult> SearchAllRoles(
             [FromUri] string keyword = "",
             [FromUri] string roleType = "",
             [FromUri] int pageNumber = 0,
             [FromUri] int pageSize = 10)
        {
            var cmd = new SearchRoleCommand
            {
                Keyword = keyword,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            var roles = await _roleService.SearchAllRoleAsync(cmd);

            if (roles == null)
            {
                return NotFound();
            }

            return Ok(roles);
        }

        /// <summary>
        /// Search Filter
        /// </summary>
        /// <param name="filter"></param>
        /// <response code="200">successful operation</response>
        /// <response code="404">No item found</response>
        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchUserRole")]
        [SwaggerResponse(200, type: typeof(UserRoleViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no Item was not found")]
        public async Task<IHttpActionResult> SearchFilter([FromBody] SearchCommand filter)
        {
            var result = await _roleService.SearchAsync(filter);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        /// <summary>
        /// Get a role
        /// </summary>
        /// <remarks>This can only be done by the logged in role.</remarks>
        /// <param name="id">The id of the role that needs to be retrieved</param>
        /// <response code="404">Role not found</response>
        [HttpGet]
        [Route("{id}")]
        [SwaggerOperation("GetRole")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the role was not found")]
        public async Task<IHttpActionResult> GetRole(Guid id)
        {
            var cmd = new GetByIdCommand
            {
                Id = id
            };

            var role = await _roleService.GetAsync(cmd);

            if (role == null)
            {
                return NotFound();
            }

            return Ok(role);
        }

        /// <summary>
        /// Create role
        /// </summary>
        /// <remarks></remarks>
        /// <param name="body">Create new role</param>
        /// <response code="200">successful operation</response>
        [HttpPost]
        [Route]
        [SwaggerOperation("CreateRoles")]
        [SwaggerResponse(200, type: typeof(RoleViewModel))]
        public async Task<IHttpActionResult> CreateRoles([FromBody] UpdateRoleViewModel body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var cmd = new CreateRoleCommand
            {
                Id = body.Id, //optional
                Name = body.Name,
                IsActive = body.IsActive,  //optional
            };

            var role = await _roleService.CreateAsync(cmd);

            return Ok(role);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [SwaggerOperation("CreateRoles")]
        [SwaggerResponse(200, type: typeof(RoleViewModel))]
        public async Task<IHttpActionResult> CreateUpdateRole([FromBody] CreateUpdateRoleCommand cmd)
        {
            if (cmd == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var role = await _roleService.CreateUpdateRole(cmd);

            return Ok(role);
        }

        /// <summary>
        /// Delete roles
        /// </summary>
        /// <remarks>Delete all roles in the array. If successful it returns total count of roles deleted.</remarks>
        /// <param name="cmd">List of field ids that needs to be deleted</param>
        /// <response code="404">No field were found</response>
        [HttpDelete]
        [Route]
        [SwaggerOperation("DeleteRoles")]
        [SwaggerResponse(200, "Returns the number of roles deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no roles was deleted (the roles(s) was not found).")]
        public async Task<IHttpActionResult> DeleteRoles([FromBody] DeleteAllRolesByIdCommand cmd)
        {
            var deleted = await _roleService.DeleteAsync(cmd);

            if (deleted == 0)
            {
                return NotFound();
            }

            return Ok(deleted);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpDelete]
        [Route("{id}")]
        [SwaggerOperation("DeleteRoles")]
        [SwaggerResponse(200, "Returns the number of roles deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no roles was deleted (the roles(s) was not found).")]
        public async Task<IHttpActionResult> DeleteRoleById(Guid id)
        {
            var cmd = new DeleteRoleByIdCommand
            {
                Id = id
            };

            var deleted = await _roleService.DeleteRoleById(cmd);

            return Ok(deleted);
        }

        /// <summary>
        /// Updated role
        /// </summary>
        /// <remarks>This can only be done by the logged in role.</remarks>
        /// <param name="cmd">Updated role name</param>
        /// <response code="404">Role not found</response>
        [HttpPut]
        [Route]
        [SwaggerOperation("UpdateRole")]
        [SwaggerResponse(200, type: typeof(RoleViewModel))]
        public async Task<IHttpActionResult> UpdateRole([FromBody] UpdateRoleCommand cmd)
        {
            if (cmd == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var result = await _roleService.UpdateAsync(cmd);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        /// <summary>
        /// Assign fields to a role
        /// </summary>
        /// <remarks></remarks>
        /// <param name="roleid"></param>
        /// <param name="body"></param>
        /// <response code="200">successful operation</response>
        [HttpPost]
        [Route("{roleid}/fields")]
        [SwaggerOperation("AssignFields")]
        [SwaggerResponse(200, "Returns the number of fields assigned to the role.", typeof(int))]
        public async Task<IHttpActionResult> AssignFields(string roleid, [FromBody] List<string> body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            if (!body.Any())
            {
                return BadRequest("No assets to be assigned to role, please add assets in the body");
            }

            var cmd = new AssignFieldsToRoleCommand
            {
                RoleId = roleid,
                Fields = body
            };

            var total = await _roleService.AssignFieldsAsync(cmd);

            if (total == Constant.NotFound)
            {
                return NotFound(); //the roleid was not found
            }

            return Ok(total);
        }
    }
}
