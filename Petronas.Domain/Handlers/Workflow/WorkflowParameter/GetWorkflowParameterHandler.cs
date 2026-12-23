using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.Workflow.WorkflowParameter;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowParameter
{
    public class GetWorkflowParameterHandler : BaseHandler, ICommandHandler<GetByIdCommand, WorkflowParameterViewModel>
    {
        public GetWorkflowParameterHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }

        public async Task<WorkflowParameterViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var result = await unitOfWork.WorkflowParameterRepository.GetQuery()
                .Where(i => i.Id == request.Id)
                .Select(m => new WorkflowParameterViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    Description = m.Description,
                    CustomImplementation = m.CustomImplementation,
                    WorkflowConfigurationId = m.WorkflowConfigurationId
                })
                .FirstOrDefaultAsync();
            return result;
        }
    }
}
