using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.MasterData
{
    public interface IMDZetoAnalyticService
    {
        Task<PaginatedResult<UaucAnalyticZetoItemViewModel>> SearchUAUCAnalyticZetoAsync(SearchUaucAnalyticZetoCommand command);
        Task<UaucAnalyticZetoItemViewModel> GetByIdAsync(GetZetoByIdCommand command);
        Task<bool> UpdateAsync(UpdateZetoCommand command);
        Task<bool> DeleteByIdAsync(DeleteZetoByIdCommand command);
        Task<List<UaucAnalyticZetoItemViewModel>> GetAllZetoViolation(GetAllZetoViolationCommand getAllZetoViolationCommand);
    }
}
