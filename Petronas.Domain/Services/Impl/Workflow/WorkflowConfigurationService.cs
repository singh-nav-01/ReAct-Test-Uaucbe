using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Workflow.WorkflowConfiguration;
using Petronas.Domain.Services.Workflow;
using Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration;
using Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration.WorkflowImportExport;
using Petronas.Model.Entities.Workflow;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.Workflow
{
    public class WorkflowConfigurationService : BaseService, IWorkflowConfigurationService
    {
        public WorkflowConfigurationService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<WorkflowConfigurationViewModel> GetAsync(GetByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, WorkflowConfigurationViewModel>(request);
        }

        public Task<bool> CheckCanDeleteWorkflowConfiguration(CheckCanDeleteWorkflowConfigurationCommand request)
        {
            return commandProcessor.ProcessAsync<CheckCanDeleteWorkflowConfigurationCommand, bool>(request);
        }

        public Task<PaginatedResult<WorkflowConfigurationViewModel>> SearchAsync(SearchWorkflowConfigurationCommand request)
        {
            return commandProcessor.ProcessAsync<SearchWorkflowConfigurationCommand, PaginatedResult<WorkflowConfigurationViewModel>>(request);
        }

        public Task<WorkflowConfigurationViewModel> CreateAsync(CreateWorkflowConfigurationCommand request)
        {
            return commandProcessor.ProcessAsync<CreateWorkflowConfigurationCommand, WorkflowConfigurationViewModel>(request);
        }

        public Task<WorkflowConfigurationViewModel> UpdateAsync(UpdateWorkflowConfigurationCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateWorkflowConfigurationCommand, WorkflowConfigurationViewModel>(request);
        }

        public Task<WorkflowConfigurationViewModel> DeleteAsync(DeleteByIdCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteByIdCommand, WorkflowConfigurationViewModel>(request);
        }

        public Task<int> DeleteAsync(DeleteAllByIdCommand<WorkflowConfiguration> request)
        {
            return commandProcessor.ProcessAsync<DeleteAllByIdCommand<WorkflowConfiguration>, int>(request);
        }

        public Task<WorkflowExportModel> ExportAsync(WorkflowExportCommand request)
        {
            return commandProcessor.ProcessAsync<WorkflowExportCommand, WorkflowExportModel>(request);
        }

        public Task<bool> ImportAsync(WorkflowImportCommand request)
        {
            return commandProcessor.ProcessAsync<WorkflowImportCommand, bool>(request);
        }
    }
}
