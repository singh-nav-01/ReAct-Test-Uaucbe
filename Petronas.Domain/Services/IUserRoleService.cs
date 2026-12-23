using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.UserRole;
using Petronas.Domain.ViewModel;
using Petronas.Model.Entities.Identity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface IUserRoleService
    {
        Task<UserRoleViewModel> GetAsync(GetByIdCommand request);
        Task<PaginatedResult<UserRoleViewModel>> SearchAsync(SearchCommand request);
        Task<UserRoleViewModel> CreateAsync(CreateUserRoleCommand request);
        Task<UserRoleViewModel> UpdateAsync(UpdateUserRoleCommand request);
        Task<UserRoleViewModel> DeleteAsync(DeleteByIdCommand request);
        Task<List<UserRoleViewModel>> GetAllUserRole(GetAllUserRoleCommand request);
        Task<int> DeleteAsync(DeleteAllByIdCommand<ApplicationRole> request);
    }
}
