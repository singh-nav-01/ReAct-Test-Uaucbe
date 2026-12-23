using Petronas.Core.Command;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.User
{
    public class DeleteAllUsersByIdHandler : ICommandHandler<DeleteAllUsersByIdCommand, int>
    {
        private readonly PetronasUserManager _userManager;

        public DeleteAllUsersByIdHandler(PetronasUserManager userManager)
        {
            _userManager = userManager;
        }

        public Task<int> ExecuteAsync(DeleteAllUsersByIdCommand request)
        {
            return _userManager.DeleteAllAsync(request.Id);
        }
    }
}
