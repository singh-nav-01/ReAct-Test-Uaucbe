using Petronas.Core.Command;
using Petronas.Domain.Commands;
using Petronas.Domain.Services.MasterData;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class ManageColorService : BaseService, IManageColorService
    {
        public ManageColorService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<bool> UpdateColorAsync(UpdateColorCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateColorCommand, bool>(request);
        }
    }
}
