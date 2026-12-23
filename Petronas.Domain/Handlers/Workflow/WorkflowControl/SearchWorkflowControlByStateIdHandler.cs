using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowControl;
using Petronas.Domain.ViewModel.Workflow.WorkflowControl;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowControl
{
    public class SearchWorkflowControlByStateIdHandler : BaseHandler, ICommandHandler<SearchWorkflowControlByStateIdCommand, List<WorkflowControlViewModel>>
    {
        public SearchWorkflowControlByStateIdHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {

        }

        public async Task<List<WorkflowControlViewModel>> ExecuteAsync(SearchWorkflowControlByStateIdCommand request)
        {
            var result = await unitOfWork.WorkflowControlRepository
                .GetQuery(c => c.WorkflowConfigurationId == request.WorkflowConfigurationId)
                .OrderBy(c => c.Name)
                .Select(m => new WorkflowControlViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    Description = m.Description,
                    Type = m.Type,
                    WorkflowConfigurationId = m.WorkflowConfigurationId
                })
                .ToListAsync();

            return result;
        }
    }
}
