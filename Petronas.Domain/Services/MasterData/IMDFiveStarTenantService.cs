using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface IMDFiveStarTenantService
    {
        Task<bool> CreateAsync(CreateMDFiveStarTenantCommand request);
        Task<bool> UpdateAsync(UpdateMDFiveStarTenantCommand request);
        Task<MDFiveStarTenantViewModel> GetByIdAsync(GetByIdCommand request);
        Task<PaginatedResult<MDFiveStarTenantViewModel>> SearchAsync(SearchCommand request);
        Task<bool> DeleteByIdAsync(DeleteMDFiveStarTenantByIdCommand request);
    }
}
