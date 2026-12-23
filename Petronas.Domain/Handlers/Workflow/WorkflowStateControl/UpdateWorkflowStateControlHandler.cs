using Autofac;
using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowStateControl;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateControl;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowStateControl
{
    public class UpdateWorkflowStateControlHandler : BaseHandler, ICommandHandler<UpdateWorkflowStateControlCommand, WorkflowStateControlDetailViewModel>
    {
        private readonly IComponentContext _componentContext;
        public UpdateWorkflowStateControlHandler(IComponentContext container, IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _componentContext = container;
        }

        public async Task<WorkflowStateControlDetailViewModel> ExecuteAsync(UpdateWorkflowStateControlCommand request)
        {
            var entity = await unitOfWork.WorkflowStateControlRepository.GetQuery().SingleOrDefaultAsync(i => i.Id == request.Id);

            if (entity == null)
            {
                return null;  //no entity found
            }
            entity.AccessMode = request.AccessMode;
            entity.Order = request.Order;
            entity.CustomImplementation = request.CustomImplementation;

            unitOfWork.WorkflowStateControlRepository.Update(entity);

            var wflAuthorDeletes = unitOfWork.WorkflowStateControlAuthorizeRepository.GetQuery().Where(c =>
                !request.WorkflowActorIds.Contains(c.WorkflowActorId) && c.WorkflowStateControlId == entity.Id);
            //delete
            foreach (var item in wflAuthorDeletes)
            {
                unitOfWork.WorkflowStateControlAuthorizeRepository.Delete(item);
            }

            //add
            foreach (var item in request.WorkflowActorIds)
            {
                var wflTaskAuthor = unitOfWork.WorkflowStateControlAuthorizeRepository.GetQuery()
                    .FirstOrDefault(
                        c => c.WorkflowActorId == item && c.WorkflowStateControlId == entity.Id);
                if (wflTaskAuthor == null)
                {
                    var addwflTaskAuthor = new Model.Entities.Workflow.WorkflowStateControlAuthorize
                    {
                        WorkflowActorId = item,
                        WorkflowStateControlId = entity.Id
                    };
                    unitOfWork.WorkflowStateControlAuthorizeRepository.Add(addwflTaskAuthor);
                }
            }

            await unitOfWork.SaveChangesAsync();

            var result = await unitOfWork.WorkflowStateControlRepository.GetQuery()
                .Where(i => i.Id == request.Id)
                .Select(wflc => new WorkflowStateControlDetailViewModel
                {
                    Id = wflc.Id,
                    WorkflowControlId = wflc.WorkflowControlId,
                    Name = wflc.WorkflowControl.Name,
                    Description = wflc.WorkflowControl.Description,
                    WorkflowStateId = wflc.WorkflowStateId,
                    AccessMode = wflc.AccessMode,
                    Order = wflc.Order,
                    CustomImplementation = wflc.CustomImplementation

                })
                .FirstOrDefaultAsync();

            return result;
        }

    }
}
