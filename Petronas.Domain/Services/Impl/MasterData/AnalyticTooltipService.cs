using Petronas.Core.Command;
using Petronas.Domain.Commands;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.MasterData;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class AnalyticTooltipService : BaseService, IAnalyticTooltipService
    {
        public AnalyticTooltipService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<bool> CreateAsync(CreateAnalyticTooltipCommand request)
        {
            return commandProcessor.ProcessAsync<CreateAnalyticTooltipCommand, bool>(request);
        }

        public Task<bool> DeleteByIdAsync(DeleteAnalyticTooltipCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteAnalyticTooltipCommand, bool>(request);
        }


        public Task<List<AnalyticTooltipViewModel>> GetTreeAsync(GetAnalyticTooltipTreeCommand request)
        {
            return commandProcessor.ProcessAsync<GetAnalyticTooltipTreeCommand, List<AnalyticTooltipViewModel>>(request);
        }

        public Task<bool> UpdateAsync(UpdateAnalyticTooltipCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateAnalyticTooltipCommand, bool>(request);
        }

        Task<AnalyticTooltipViewModel> IAnalyticTooltipService.GetAsync(GetByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, AnalyticTooltipViewModel>(request);
        }
    }
}
