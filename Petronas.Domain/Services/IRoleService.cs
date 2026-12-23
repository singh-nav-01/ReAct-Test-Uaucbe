using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Role;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface IRoleService
    {
        Task<RoleViewModel> GetAsync(GetByIdCommand request);
        Task<PaginatedResult<RoleViewModel>> SearchAllRoleAsync(SearchRoleCommand request);
        Task<PaginatedResult<RoleViewModel>> SearchAsync(SearchCommand request);
        Task<RoleViewModel> CreateAsync(CreateRoleCommand request);
        Task<RoleViewModel> UpdateAsync(UpdateRoleCommand request);
        Task<RoleViewModel> DeleteAsync(DeleteByIdCommand request);
        Task<int> AssignFieldsAsync(AssignFieldsToRoleCommand request);
        Task<int> DeleteAsync(DeleteAllRolesByIdCommand request);
        Task<bool> CreateUpdateRole(CreateUpdateRoleCommand request);
        Task<bool> DeleteRoleById(DeleteRoleByIdCommand request);
    }
}
