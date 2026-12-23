using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.FindingActionItem;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.FindingActionItem
{
    public class DeleteFindingHandler : BaseHandler, ICommandHandler<FindingDeleteByIdCommand, bool>
    {
        public DeleteFindingHandler(IPetronasHistoryTrackingUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public bool Execute(FindingDeleteByIdCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(FindingDeleteByIdCommand request)
        {
            var entity = await unitOfWork.FindingRepository.GetByIdAsync(request.Id);
            if (entity == null)
            {
                return false;
            }
            else
            {
                var statusRecord = await unitOfWork.WorkflowInstanceRepository
                    .GetQuery()
                    .Where(c => c.RecordId == request.Id)
                    .Select(c => c.WorkflowState.DisplayName)
                    .FirstOrDefaultAsync();

                if (statusRecord == Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Draft)
                {
                    var listActionItem = unitOfWork.ActionItemRepository.GetQuery().Where(x => x.FindingId == request.Id).ToList();
                    listActionItem.ForEach(x => unitOfWork.ActionItemRepository.Delete(x));

                    unitOfWork.FindingRepository.Delete(c => c.Id == request.Id);
                    await unitOfWork.SaveChangesAsync();

                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
    }
}
