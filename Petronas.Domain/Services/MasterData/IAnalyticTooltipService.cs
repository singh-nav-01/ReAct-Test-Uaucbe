using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.MasterData;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.MasterData
{
    public interface IAnalyticTooltipService
    {
        Task<AnalyticTooltipViewModel> GetAsync(GetByIdCommand request);
        Task<bool> CreateAsync(CreateAnalyticTooltipCommand request);
        Task<bool> UpdateAsync(UpdateAnalyticTooltipCommand request);
        Task<bool> DeleteByIdAsync(DeleteAnalyticTooltipCommand request);
        Task<List<AnalyticTooltipViewModel>> GetTreeAsync(GetAnalyticTooltipTreeCommand request);
    }
}
