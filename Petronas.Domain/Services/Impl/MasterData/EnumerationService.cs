using Petronas.Core.Command;
using Petronas.Domain.Commands.MasterData.Enumeration;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class EnumerationService : BaseService, IEnumerationService
    {
        public EnumerationService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<IEnumerable<KeyValueViewModel>> GetEnumerationItemsForSelectionAsync(GetEnumerationItemsCommand request)
        {
            return commandProcessor.ProcessAsync<GetEnumerationItemsCommand, IEnumerable<KeyValueViewModel>>(request);
        }
    }
}
