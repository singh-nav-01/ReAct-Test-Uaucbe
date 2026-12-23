using Autofac;
using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateTask;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowStateTask
{
    public class GetWorkflowStateTaskHandler : BaseHandler, ICommandHandler<GetByIdCommand, WorkflowStateTaskDetailViewModel>
    {
        private readonly IComponentContext _componentContext;
        public GetWorkflowStateTaskHandler(IComponentContext container, IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
            _componentContext = container;
        }

        public async Task<WorkflowStateTaskDetailViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var result = await unitOfWork.WorkflowStateTaskRepository.GetQuery()
                .Where(i => i.Id == request.Id)
                .Select(wflt => new WorkflowStateTaskDetailViewModel
                {
                    Id = wflt.Id,
                    WorkflowStateId = wflt.WorkflowStateId,
                    Name = wflt.Name,
                    Description = wflt.Description,
                    UrlForDetail = wflt.UrlForDetail,
                    RequiredAction = wflt.RequiredAction,
                    CustomImplementation = wflt.CustomImplementation,
                    WorkflowActorIds = wflt.WorkflowStateTaskAuthorizes.Select(c => c.WorkflowActorId)
                })
                .FirstOrDefaultAsync();

            return result;
        }
    }
}
