using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData;
using Petronas.Domain.ViewModel.MasterData;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.MasterData
{
    public interface IMDCompanyService
    {
        Task<PaginatedResult<MdCompanyViewModel>> SearchAsync(SearchCommand request);
        Task<bool> CreateAsync(CreateMdCompanyCommand request);
        Task<bool> UpdateAsync(UpdateMdCompanyCommand request);
        Task<MdCompanyViewModel> GetByIdAsync(GetByIdCommand request);
        Task<bool> DeleteByIdAsync(DeleteMdCompanyByIdCommand request);
    }
}
