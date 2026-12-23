using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.RootCause;
using System;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.RootCause
{
    public class DeleteRootCauseHandler : BaseHandler, ICommandHandler<DeleteRootCauseByIdCommand, bool>
    {
        public DeleteRootCauseHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }
        public bool Execute(DeleteRootCauseByIdCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(DeleteRootCauseByIdCommand request)
        {
            var rootCause = await unitOfWork.RootCauseRepository
                .GetQuery(true)
                .AnyAsync(x => x.Id == request.Id);

            if (rootCause)
            {
                unitOfWork.RootCauseRepository.Delete(c => c.Id == request.Id);
                await unitOfWork.SaveChangesAsync();
                return true;
            }
            return false;

        }

    }
}
