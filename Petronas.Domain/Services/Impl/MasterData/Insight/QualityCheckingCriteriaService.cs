using Petronas.Core.Command;
using Petronas.Domain.Commands;
using Petronas.Domain.Services.MasterData;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData.Insight
{
    public class QualityCheckingCriteriaService : BaseService, IQualityCheckingCriteriaService
    {
        public QualityCheckingCriteriaService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<bool> UpdateAsync(UpdateQualityCheckingCriteriaCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateQualityCheckingCriteriaCommand, bool>(request);
        }
    }
}
