using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Workflow.WorkflowConfiguration;
using Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration;
using Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration.WorkflowImportExport;
using Petronas.Model.Entities.Workflow;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Workflow
{
    public interface IWorkflowConfigurationService
    {
        Task<WorkflowConfigurationViewModel> GetAsync(GetByIdCommand request);
        Task<PaginatedResult<WorkflowConfigurationViewModel>> SearchAsync(SearchWorkflowConfigurationCommand request);
        Task<bool> CheckCanDeleteWorkflowConfiguration(CheckCanDeleteWorkflowConfigurationCommand request);
        Task<WorkflowConfigurationViewModel> CreateAsync(CreateWorkflowConfigurationCommand request);
        Task<WorkflowConfigurationViewModel> UpdateAsync(UpdateWorkflowConfigurationCommand request);
        Task<WorkflowConfigurationViewModel> DeleteAsync(DeleteByIdCommand request);
        Task<int> DeleteAsync(DeleteAllByIdCommand<WorkflowConfiguration> request);
        Task<WorkflowExportModel> ExportAsync(WorkflowExportCommand request);
        Task<bool> ImportAsync(WorkflowImportCommand request);
    }
}
