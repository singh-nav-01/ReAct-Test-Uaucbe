using Autofac;
using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.Workflow.WorkflowControl;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowControl
{
    public class GetWorkflowControlHandler : BaseHandler, ICommandHandler<GetByIdCommand, WorkflowControlDetailViewModel>
    {
        private readonly IComponentContext _componentContext;
        public GetWorkflowControlHandler(IComponentContext container, IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
            _componentContext = container;
        }

        public async Task<WorkflowControlDetailViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var result = await unitOfWork.WorkflowControlRepository.GetQuery()
                .Where(i => i.Id == request.Id)
                .Select(wflc => new WorkflowControlDetailViewModel
                {
                    Id = wflc.Id,
                    Name = wflc.Name,
                    Description = wflc.Description,
                    Type = wflc.Type,
                    WorkflowConfigurationId = wflc.WorkflowConfigurationId
                })
                .FirstOrDefaultAsync();
            return result;
        }
    }
}
