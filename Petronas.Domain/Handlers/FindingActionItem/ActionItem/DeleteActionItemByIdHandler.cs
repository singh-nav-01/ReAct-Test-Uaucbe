using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.FindingActionItem
{
    public class DeleteActionItemByIdHandler : BaseHandler, ICommandHandler<DeleteByIdCommand, bool>
    {
        public DeleteActionItemByIdHandler(IPetronasHistoryTrackingUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public bool Execute(DeleteByIdCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(DeleteByIdCommand request)
        {
            var entity = await unitOfWork.ActionItemRepository
                .GetQuery()
                .Where(c => c.Id == request.Id).FirstOrDefaultAsync();

            if (entity == null || entity.Status != Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.Draft)
                return false;

            unitOfWork.ActionItemRepository.Delete(c => c.Id == request.Id);
            unitOfWork.WorkflowTaskViewRepository.Delete(t => t.RecordId == entity.Id);

            if (!await unitOfWork.ActionItemRepository
                    .GetQuery(t => t.Id != request.Id && t.FindingId == entity.FindingId).AnyAsync())
            {
                unitOfWork.FindingRepository.Delete(t => t.Id == entity.FindingId);
                unitOfWork.WorkflowTaskViewRepository.Delete(t => t.RecordId == entity.FindingId);
            }

            await unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}

