using Petronas.Core.Command;
using Petronas.Core.ViewModel;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.IGA;
using Petronas.Domain.Commands.Role;
using Petronas.Domain.Commands.User;
using Petronas.Domain.Handlers.IGA;
using Petronas.Domain.Helpers;
using Petronas.Domain.Services;
using Petronas.Domain.ViewModel.IGA;
using Petronas.WebApi.Filters;
using System;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.ExternalService
{
    [RoutePrefix("v1/iga")]
    [AllowAnonymous]
    [ApiKeyAuthorize("IGA")]
    public class IgaController : BaseController
    {
        private readonly ICommandProcessor _commandProcessor;
        private readonly IRoleService _roleService;
        private readonly IUserService _userService;

        ///<Summary>
        /// 
        ///</Summary>
        public IgaController(ICommandProcessor commandProcessor, IRoleService roleService, IUserService userService)
        {
            _commandProcessor = commandProcessor;
            _roleService = roleService;
            _userService = userService;
        }

        [HttpGet]
        [Route("credential-source")]
        public async Task<IHttpActionResult> GetAllCredentialSource(
            [FromUri] bool includeInactive = false)
        {
            var items = GlobalStaticCache.ListCredentialSourceKeyValue;

            if (items == null)
                return NotFound();

            return Ok(items);
        }

        [HttpGet]

        [Route("role")]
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

        [HttpGet]
        [Route("organization-tree")]
        public async Task<IHttpActionResult> GetOrganizationTree(
            [FromUri] bool includeInactive = false)
        {
            var res =
                await _commandProcessor.ProcessAsync<IgaGetTreeCommand, AppResult<IgaTreeDto>>(new IgaGetTreeCommand());

            return Ok(res);
        }

        [HttpGet]
        [Route("user/{id}")]
        public async Task<IHttpActionResult> GetUserInformationById(Guid id)
        {
            var cmd = new GetUserInformationByIdCommand()
            {
                Id = id
            };

            var userInformation = await _userService.GetUserInformationById(cmd);
            if (userInformation == null) return NotFound();

            return Ok(userInformation);
        }

        [HttpPost]
        [Route("user/filter")]
        public async Task<IHttpActionResult> FilterUser([FromBody] FilterUserCommand filter)
        {
            var userProfiles = await _userService.FilterUserAsync(filter);

            if (userProfiles == null)
            {
                return NotFound();
            }

            return Ok(userProfiles);
        }

        [HttpPost]
        [Route("user/roles")]
        public async Task<IHttpActionResult> GetUserRoles([FromBody] IgaGetUserRolesCommand filter)
        {
            var res = await _commandProcessor
                .ProcessAsync<IgaGetUserRolesCommand, AppResult<PaginatedResult<IgaGetUserRolesDto>>>(filter);

            return Ok(res);
        }

        [HttpPost]
        [Route("user")]
        public async Task<IHttpActionResult> CreateUpdateUser([FromBody] IgaUpdateUserCommand command)
        {
            var res = await _commandProcessor
                .ProcessAsync<IgaUpdateUserCommand, AppResult<Guid>>(command);

            if (res.IsSuccess)
            {
                var cmd = new GetUserInformationByIdCommand()
                {
                    Id = res.Data
                };

                var userInformation = await _userService.GetUserInformationById(cmd);
                if (userInformation is null)
                {
                    return Ok(AppResult<bool>.Fail("User not found"));
                }
                return Ok(AppResult<UserInformationViewModel>.Ok(userInformation));
            }

            return Ok(res);
        }

        [HttpPost]
        [Route("user/role")]
        public async Task<IHttpActionResult> AssignRole([FromBody] IgaAssignRoleCommand command)
        {
            var res = await _commandProcessor
                .ProcessAsync<IgaAssignRoleCommand, AppResult<bool>>(command);

            return Ok(res);
        }

        [HttpDelete]
        [Route("user/role")]
        public async Task<IHttpActionResult> DeleteRole([FromBody] IgaDeleteRoleCommand command)
        {
            var res = await _commandProcessor
                .ProcessAsync<IgaDeleteRoleCommand, AppResult<bool>>(command);

            return Ok(res);
        }
    }
}
