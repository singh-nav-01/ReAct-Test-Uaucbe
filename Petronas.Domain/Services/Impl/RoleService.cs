using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Role;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl
{
    public class RoleService : BaseService, IRoleService
    {
        public RoleService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<RoleViewModel> GetAsync(GetByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, RoleViewModel>(request);
        }

        public Task<PaginatedResult<RoleViewModel>> SearchAsync(SearchCommand request)
        {
            return commandProcessor.ProcessAsync<SearchCommand, PaginatedResult<RoleViewModel>>(request);
        }

        public Task<RoleViewModel> CreateAsync(CreateRoleCommand request)
        {
            return commandProcessor.ProcessAsync<CreateRoleCommand, RoleViewModel>(request);
        }

        public Task<RoleViewModel> UpdateAsync(UpdateRoleCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateRoleCommand, RoleViewModel>(request);
        }

        public Task<RoleViewModel> DeleteAsync(DeleteByIdCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteByIdCommand, RoleViewModel>(request);
        }

        public Task<int> AssignFieldsAsync(AssignFieldsToRoleCommand request)
        {
            return commandProcessor.ProcessAsync<AssignFieldsToRoleCommand, int>(request);
        }

        public Task<int> DeleteAsync(DeleteAllRolesByIdCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteAllRolesByIdCommand, int>(request);
        }

        public Task<bool> CreateUpdateRole(CreateUpdateRoleCommand request)
        {
            return commandProcessor.ProcessAsync<CreateUpdateRoleCommand, bool>(request);
        }

        public Task<bool> DeleteRoleById(DeleteRoleByIdCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteRoleByIdCommand, bool>(request);
        }

        public Task<PaginatedResult<RoleViewModel>> SearchAllRoleAsync(SearchRoleCommand request)
        {
            return commandProcessor.ProcessAsync<SearchRoleCommand, PaginatedResult<RoleViewModel>>(request);
        }
    }
}
