using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.UserRole;
using Petronas.Domain.ViewModel;
using Petronas.Model.Entities.Identity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl
{
    public class UserRoleService : BaseService, IUserRoleService
    {
        public UserRoleService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<UserRoleViewModel> GetAsync(GetByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, UserRoleViewModel>(request);
        }

        public Task<PaginatedResult<UserRoleViewModel>> SearchAsync(SearchCommand request)
        {
            return commandProcessor.ProcessAsync<SearchCommand, PaginatedResult<UserRoleViewModel>>(request);
        }

        public Task<UserRoleViewModel> CreateAsync(CreateUserRoleCommand request)
        {
            return commandProcessor.ProcessAsync<CreateUserRoleCommand, UserRoleViewModel>(request);
        }

        public Task<UserRoleViewModel> UpdateAsync(UpdateUserRoleCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateUserRoleCommand, UserRoleViewModel>(request);
        }

        public Task<UserRoleViewModel> DeleteAsync(DeleteByIdCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteByIdCommand, UserRoleViewModel>(request);
        }

        public Task<int> DeleteAsync(DeleteAllByIdCommand<ApplicationRole> request)
        {
            return commandProcessor.ProcessAsync<DeleteAllByIdCommand<ApplicationRole>, int>(request);
        }

        public Task<List<UserRoleViewModel>> GetAllUserRole(GetAllUserRoleCommand request)
        {
            return commandProcessor.ProcessAsync<GetAllUserRoleCommand, List<UserRoleViewModel>>(request);
        }
    }
}
