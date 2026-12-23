using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.Priority;
using System;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.Priority
{
    public class DeletePriorityHandler : BaseHandler, ICommandHandler<DeletePriorityByIdCommand, bool>
    {
        public DeletePriorityHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public bool Execute(DeletePriorityByIdCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(DeletePriorityByIdCommand request)
        {
            var entity = await unitOfWork.PriorityRepository.GetQuery(true).AnyAsync(i => i.Id == request.Id);

            if (entity)
            {
                unitOfWork.PriorityRepository.Delete(c => c.Id == request.Id);
                await unitOfWork.SaveChangesAsync();
                return true;
            }

            return false;
        }
    }
}