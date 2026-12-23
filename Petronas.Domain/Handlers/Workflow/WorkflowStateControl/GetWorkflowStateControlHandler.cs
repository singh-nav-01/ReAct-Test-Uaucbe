using Autofac;
using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateControl;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowStateControl
{
    public class GetWorkflowStateControlHandler : BaseHandler, ICommandHandler<GetByIdCommand, WorkflowStateControlDetailViewModel>
    {
        private readonly IComponentContext _componentContext;
        public GetWorkflowStateControlHandler(IComponentContext container, IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
            _componentContext = container;
        }

        public async Task<WorkflowStateControlDetailViewModel> ExecuteAsync(GetByIdCommand request)
        {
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
                    CustomImplementation = wflc.CustomImplementation,
                    WorkflowActorIds = wflc.WorkflowStateControlAuthorizes.Select(c => c.WorkflowActorId)
                })
                .FirstOrDefaultAsync();
            return result;
        }
    }
}
