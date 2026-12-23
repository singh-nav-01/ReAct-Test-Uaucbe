using Petronas.Core.Command;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Role
{
    public class DeleteAllRolesByIdHandler : ICommandHandler<DeleteAllRolesByIdCommand, int>
    {
        private readonly PetronasRoleManager _roleManager;

        public DeleteAllRolesByIdHandler(PetronasRoleManager roleManager)
        {
            _roleManager = roleManager;
        }

        public Task<int> ExecuteAsync(DeleteAllRolesByIdCommand request)
        {
            return _roleManager.DeleteAllAsync(request.Id);
        }
    }
}
