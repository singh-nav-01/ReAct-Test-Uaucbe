using Petronas.Domain.Commands;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.MasterData
{
    public interface IQualityCheckingCriteriaService
    {
        Task<bool> UpdateAsync(UpdateQualityCheckingCriteriaCommand request);
    }
}
