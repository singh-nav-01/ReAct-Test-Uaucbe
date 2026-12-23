using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.User;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.User
{
    public class DeleteUserInformationByIdHandler : BaseHandler, ICommandHandler<DeleteUserInformationByIdCommand, bool>
    {
        public DeleteUserInformationByIdHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<bool> ExecuteAsync(DeleteUserInformationByIdCommand request)
        {
            var user = await unitOfWork.UserRepository.GetQuery()
                .Where(m => m.Id == request.Id)
                .FirstOrDefaultAsync();

            if (user != null)
            {
                unitOfWork.UserRepository.Delete(user);
                await unitOfWork.SaveChangesAsync();
                return true;
            }

            return false;
        }
    }
}
