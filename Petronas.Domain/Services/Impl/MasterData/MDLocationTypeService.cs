using Petronas.Core.Command;
using Petronas.Domain.Commands.MasterData.MDLocationType;
using Petronas.Domain.ViewModel.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class MDLocationTypeService : BaseService, IMDLocationTypeService
    {
        public MDLocationTypeService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<bool> CreateUpdateAsync(CreateUpdateMDLocationTypeCommand request)
        {
            return commandProcessor.ProcessAsync<CreateUpdateMDLocationTypeCommand, bool>(request);
        }

        public Task<IEnumerable<KeyValueViewModel>> GetLocationTypesForSelectionAsync(GetLocationTypesCommand request)
        {
            return commandProcessor.ProcessAsync<GetLocationTypesCommand, IEnumerable<KeyValueViewModel>>(request);
        }

    }
}
