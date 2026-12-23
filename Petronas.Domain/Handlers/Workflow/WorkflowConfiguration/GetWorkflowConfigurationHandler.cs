using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowConfiguration
{
    public class GetWorkflowConfigurationHandler : BaseHandler, ICommandHandler<GetByIdCommand, WorkflowConfigurationViewModel>
    {
        public GetWorkflowConfigurationHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }

        public async Task<WorkflowConfigurationViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var result = await unitOfWork.WorkflowConfigurationRepository.GetQuery()
                .Where(i => i.Id == request.Id)
                .Select(wflc => new WorkflowConfigurationViewModel
                {
                    Id = wflc.Id,
                    Name = wflc.Name,
                    Description = wflc.Description
                })
                .FirstOrDefaultAsync();
            return result;
        }
    }
}
