
using Petronas.Core.Command;
using Petronas.Domain.Commands.RoleGroupPropertyUserMapping;
using Petronas.Domain.ViewModel.MasterData;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class RoleGroupPropertyUserMappingService : CrudServiceBase<RoleGroupPropertyUserMappingViewModel, CreateRoleGroupPropertyUserMappingCommand, UpdateRoleGroupPropertyUserMappingCommand, SearchRoleGroupPropertyUserMappingCommand>
    {
        public RoleGroupPropertyUserMappingService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }
    }
}
