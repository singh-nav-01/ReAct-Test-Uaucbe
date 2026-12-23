using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.FindingActionItem;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.FindingActionItem
{
    public class CountActionItemHandler : BaseHandler, ICommandHandler<ActionItemCountCommand, int>
    {
        public CountActionItemHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {

        }

        public int Execute(ActionItemCountCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<int> ExecuteAsync(ActionItemCountCommand request)
        {
            var actionItemFindingId = (await unitOfWork.ActionItemRepository.GetByIdAsync(request.Id)).FindingId;

            var finding = await unitOfWork.FindingRepository.GetQuery().AnyAsync(c => c.Id == actionItemFindingId);

            int totalCount = 2;

            if (finding)
            {
                var findingId = (await unitOfWork.FindingRepository.GetByIdAsync(actionItemFindingId)).Id;
                var query = unitOfWork.ActionItemRepository.GetQuery().Where(m => m.FindingId.Equals(findingId));
                totalCount = query.Count();
                return totalCount;
            }
            else
            {
                return totalCount;
            }
        }


    }
}
