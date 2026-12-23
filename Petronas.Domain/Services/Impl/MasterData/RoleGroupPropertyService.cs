using Petronas.Core.Command;
using Petronas.Domain.Commands.RoleGroupProperty;
using Petronas.Domain.ViewModel.MasterData;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class RoleGroupPropertyService : CrudServiceBase<RoleGroupPropertyViewModel, CreateRoleGroupPropertyCommand, UpdateRoleGroupPropertyCommand, SearchRoleGroupPropertyCommand>
    {
        public RoleGroupPropertyService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }
    }
}