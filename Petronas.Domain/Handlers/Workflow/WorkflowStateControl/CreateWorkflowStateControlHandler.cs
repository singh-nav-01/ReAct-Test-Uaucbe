using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowStateControl;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateControl;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowStateControl
{
    public class CreateWorkflowStateControlHandler : BaseHandler, ICommandHandler<CreateWorkflowStateControlCommand, WorkflowStateControlViewModel>
    {
        public CreateWorkflowStateControlHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        public async Task<WorkflowStateControlViewModel> ExecuteAsync(CreateWorkflowStateControlCommand request)
        {
            //validate
            var exist = await unitOfWork.WorkflowStateControlRepository.GetQuery()
                .AnyAsync(m => m.WorkflowStateId == request.WorkflowStateId &&
                               m.WorkflowControlId == request.WorkflowControlId);

            if (exist)
                throw new ArgumentException(Constant.ErrorFromServer + "This Workflow State Control already exists.");

            var entity = new Model.Entities.Workflow.WorkflowStateControl
            {
                WorkflowControlId = request.WorkflowControlId,
                WorkflowStateId = request.WorkflowStateId,
                AccessMode = request.AccessMode,
                Order = request.Order
            };

            unitOfWork.WorkflowStateControlRepository.Add(entity);

            //Add WorkflowStateControlAuthorize
            if (request.WorkflowActorIds != null && request.WorkflowActorIds.Any())
            {
                foreach (var item in request.WorkflowActorIds)
                {
                    var wflEmailAuthor = new Model.Entities.Workflow.WorkflowStateControlAuthorize
                    {
                        WorkflowActorId = item,
                        WorkflowStateControlId = entity.Id
                    };
                    unitOfWork.WorkflowStateControlAuthorizeRepository.Add(wflEmailAuthor);
                }
            }

            await unitOfWork.SaveChangesAsync();

            return new WorkflowStateControlViewModel
            {
                Id = entity.Id,
                WorkflowControlId = request.WorkflowControlId,
                Name = entity.WorkflowControl.Name,
                Description = entity.WorkflowControl.Description,
                WorkflowStateId = request.WorkflowStateId,
                AccessMode = request.AccessMode,
                Order = request.Order
                //TODO: need to update
            };
        }
    }
}
