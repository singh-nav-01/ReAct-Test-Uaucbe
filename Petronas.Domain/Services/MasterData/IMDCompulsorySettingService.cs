using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.CompulsorySetting;
using Petronas.Domain.ViewModel.MasterData.CompulsorySetting;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface IMDCompulsorySettingService
    {
        Task<PaginatedResult<MDCompulsorySettingViewModel>> SearchAsync(SearchCommand request);
        Task<bool> CreateAsync(CreateCompulsorySettingCommand request);
        Task<bool> UpdateAsync(UpdateCompulsorySettingCommand request);
        Task<MDCompulsorySettingViewModel> GetByIdAsync(GetByIdCommand request);
        Task<bool> DeleteByIdAsync(DeleteCompulsorySettingByIdCommand request);
    }
}
