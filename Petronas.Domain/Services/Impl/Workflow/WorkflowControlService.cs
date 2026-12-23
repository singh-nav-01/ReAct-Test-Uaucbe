using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Workflow.WorkflowControl;
using Petronas.Domain.Services.Workflow;
using Petronas.Domain.ViewModel.Workflow.WorkflowControl;
using Petronas.Model.Entities.Workflow;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.Workflow
{
    public class WorkflowControlService : BaseService, IWorkflowControlService
    {
        public WorkflowControlService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<WorkflowControlDetailViewModel> GetAsync(GetByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, WorkflowControlDetailViewModel>(request);
        }

        public Task<PaginatedResult<WorkflowControlViewModel>> SearchAsync(SearchWorkflowControlCommand request)
        {
            return commandProcessor.ProcessAsync<SearchWorkflowControlCommand, PaginatedResult<WorkflowControlViewModel>>(request);
        }

        public Task<List<WorkflowControlViewModel>> SearchByStateId(SearchWorkflowControlByStateIdCommand request)
        {
            return commandProcessor.ProcessAsync<SearchWorkflowControlByStateIdCommand, List<WorkflowControlViewModel>>(request);
        }

        public Task<WorkflowControlViewModel> CreateAsync(CreateWorkflowControlCommand request)
        {
            return commandProcessor.ProcessAsync<CreateWorkflowControlCommand, WorkflowControlViewModel>(request);
        }

        public Task<WorkflowControlDetailViewModel> UpdateAsync(UpdateWorkflowControlCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateWorkflowControlCommand, WorkflowControlDetailViewModel>(request);
        }

        public Task<WorkflowControlViewModel> DeleteAsync(DeleteByIdCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteByIdCommand, WorkflowControlViewModel>(request);
        }

        public Task<int> DeleteAsync(DeleteAllByIdCommand<WorkflowControl> request)
        {
            return commandProcessor.ProcessAsync<DeleteAllByIdCommand<WorkflowControl>, int>(request);
        }
    }
}
