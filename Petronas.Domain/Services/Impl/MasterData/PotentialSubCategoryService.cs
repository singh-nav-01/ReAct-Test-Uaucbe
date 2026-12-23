using Petronas.Core.Command;
using Petronas.Domain.Commands;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.MasterData;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class PotentialSubCategoryService : BaseService, IPotentialSubCategoryService
    {
        public PotentialSubCategoryService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<List<PotentialSubCategoryViewModel>> GetAllAsync(GetAllPotentialSubCategoryCommand request)
        {
            return commandProcessor.ProcessAsync<GetAllPotentialSubCategoryCommand, List<PotentialSubCategoryViewModel>>(request);
        }

        public Task<bool> SyncAsync(SyncPotentialSubCategoryCommand request)
        {
            return commandProcessor.ProcessAsync<SyncPotentialSubCategoryCommand, bool>(request);
        }

        public Task<bool> UpdateAsync(UpdatePotentialSubCategoryCommand request)
        {
            return commandProcessor.ProcessAsync<UpdatePotentialSubCategoryCommand, bool>(request);
        }
    }
}