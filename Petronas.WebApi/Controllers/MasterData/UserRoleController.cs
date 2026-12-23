using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.UserRole;
using Petronas.Domain.Services;
using Petronas.Domain.ViewModel;
using Petronas.Model.Entities.Identity;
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
    [RoutePrefix("v1/userRole")]
    public class UserRoleController : BaseController
    {
        private readonly IUserRoleService _userRoleService;
        ///<Summary>
        /// 
        ///</Summary>
        public UserRoleController(IUserRoleService service)
        {
            _userRoleService = service;
        }

        /// <summary>
        /// Create User Role
        /// </summary>
        /// <remarks></remarks>
        /// <param name="cmd">Create a  new User Role.</param>
        /// <response code="200">successful operation</response>
        [HttpPost]
        [Route]
        [SwaggerOperation("CreateUserRole")]
        [SwaggerResponse(200, type: typeof(UserRoleViewModel))]
        public async Task<IHttpActionResult> CreateUserRole([FromBody] CreateUserRoleCommand cmd)
        {
            if (cmd == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var result = await _userRoleService.CreateAsync(cmd);

            return Ok(result);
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
            var result = await _userRoleService.SearchAsync(filter);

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
        [Route("allUserRole")]
        [SwaggerResponse(200, type: typeof(UserRoleViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no User Role was not found")]
        public async Task<IHttpActionResult> GetAllUserRole()
        {
            var cmd = new GetAllUserRoleCommand();

            var result = await _userRoleService.GetAllUserRole(cmd);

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
        [Route("allUserRoleExceptAdmin")]
        [SwaggerResponse(200, type: typeof(UserRoleViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no User Role was not found")]
        public async Task<IHttpActionResult> GetAllUserRoleExceptAdmin()
        {
            var cmd = new GetAllUserRoleCommand() { IsExceptAdmin = true };

            var result = await _userRoleService.GetAllUserRole(cmd);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        /// <summary>
        /// Get a userRole
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="id">The id of the userRole that needs to be retrieved</param>
        /// <param name="includeInactive">Only admin can view inactive items</param>
        /// <response code="404">Cluster not found</response>
        [HttpGet]
        [Route("userRole/{id}")]
        [SwaggerOperation("GetUserRole")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the user role was not found")]
        public async Task<IHttpActionResult> GetUserRoleById(Guid id, [FromUri] bool includeInactive = false)
        {
            var cmd = new GetByIdCommand
            {
                Id = id,
                IncludeInactive = includeInactive
            };

            var result = await _userRoleService.GetAsync(cmd);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        /// <summary>
        /// Delete userRole
        /// </summary>
        /// <remarks>Delete all userRole in the array. If successful it returns total count of userRole deleted.</remarks>
        /// <param name="body">List of field ids that needs to be deleted</param>
        /// <response code="404">No field were found</response>
        [HttpDelete]
        [Route("userRole")]
        [SwaggerOperation("DeleteUserRole")]
        [SwaggerResponse(200, "Returns the number of userRole deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteUserRole([FromBody] Guid[] body)
        {
            var cmd = new DeleteAllByIdCommand<ApplicationRole>
            {
                Id = body
            };

            var deleted = await _userRoleService.DeleteAsync(cmd);

            if (deleted == 0)
            {
                return NotFound();
            }

            return Ok(deleted);
        }

        /// <summary>
        /// Update an userRole
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="cmd">Update an userRole</param>
        /// <response code="404">userRole not found</response>
        [HttpPut]
        [Route("userRole")]
        [SwaggerOperation("UpdateUserRole")]
        [SwaggerResponse(200, type: typeof(UserViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the user role was not found")]
        public async Task<IHttpActionResult> UpdateUserRole([FromBody] UpdateUserRoleCommand cmd)
        {
            if (cmd == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var result = await _userRoleService.UpdateAsync(cmd);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }
    }
}
