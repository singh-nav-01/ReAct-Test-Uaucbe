using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowConfiguration;
using Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration.WorkflowImportExport;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowConfiguration
{
    public class GetWorkflowExportHandler : BaseHandler, ICommandHandler<WorkflowExportCommand, WorkflowExportModel>
    {
        public GetWorkflowExportHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }

        public async Task<WorkflowExportModel> ExecuteAsync(WorkflowExportCommand request)
        {
            var workflowConfigurationQuery = unitOfWork.WorkflowConfigurationRepository.GetQueryWithDeleted();
            var workflowControlQuery = unitOfWork.WorkflowControlRepository.GetQueryWithDeleted();
            var workflowActorQuery = unitOfWork.WorkflowActorRepository.GetQueryWithDeleted();
            var workflowParameterQuery = unitOfWork.WorkflowParameterRepository.GetQueryWithDeleted();
            var workflowStateQuery = unitOfWork.WorkflowStateRepository.GetQueryWithDeleted();
            var workflowStateControlQuery = unitOfWork.WorkflowStateControlRepository.GetQueryWithDeleted();
            var workflowStateControlAuthorizeQuery =
                unitOfWork.WorkflowStateControlAuthorizeRepository.GetQueryWithDeleted();
            var workflowCommandQuery = unitOfWork.WorkflowStateCommandRepository.GetQueryWithDeleted();
            var workflowCommandAuthorizeQuery = unitOfWork.WorkflowStateCommandAuthorizeRepository.GetQueryWithDeleted();
            var workflowStateTaskQuery = unitOfWork.WorkflowStateTaskRepository.GetQueryWithDeleted();
            var workflowStateEmailQuery = unitOfWork.WorkflowStateEmailRepository.GetQueryWithDeleted();
            var workflowStateTaskAuthorizeQuery = unitOfWork.WorkflowStateTaskAuthorizeRepository.GetQueryWithDeleted();
            var workflowStateEmailAuthorizeQuery = unitOfWork.WorkflowStateEmailAuthorizeRepository.GetQueryWithDeleted();

            var workflowConfigurations = workflowConfigurationQuery
                .Where(x => request.WorkflowConfigurationIds.Contains(x.Id))
                .OrderBy(x => x.Name)
                .Select(x => new WorkflowConfigurationModel
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description
                })
                .ToList();

            var workflowControls = workflowControlQuery
                .Where(x => request.WorkflowConfigurationIds.Contains(x.WorkflowConfigurationId))
                .OrderBy(x => x.WorkflowConfigurationId)
                .ThenBy(x => x.Name)
                .Select(x => new WorkflowControlModel
                {
                    Id = x.Id,
                    WorkflowConfigurationId = x.WorkflowConfigurationId,
                    Name = x.Name,
                    Description = x.Description,
                    Type = x.Type,
                    IsDeleted = x.IsDeleted
                })
                .ToList();

            var workflowStates = workflowStateQuery
                .Where(x => request.WorkflowConfigurationIds.Contains(x.WorkflowConfigurationId))
                .OrderBy(x => x.WorkflowConfigurationId)
                .ThenBy(x => x.Order)
                .Select(x => new WorkflowStateModel
                {
                    Id = x.Id,
                    WorkflowConfigurationId = x.WorkflowConfigurationId,
                    InternalName = x.InternalName,
                    DisplayName = x.DisplayName,
                    Order = x.Order,
                    IsBegin = x.IsBegin,
                    CustomImplementation = x.CustomImplementation,
                    IsDeleted = x.IsDeleted
                })
                .ToList();

            var workflowStateIds = workflowStates.Select(x => x.Id).ToList();
            var workflowControlIds = workflowControls.Select(x => x.Id).ToList();

            var workflowStateControls = workflowStateControlQuery
                .Where(x => workflowStateIds.Contains(x.WorkflowStateId)
                            && workflowControlIds.Contains(x.WorkflowControlId))
                .OrderBy(x => x.WorkflowStateId)
                .ThenBy(x => x.WorkflowControlId)
                .Select(x => new WorkflowStateControlModel
                {
                    Id = x.Id,
                    WorkflowControlId = x.WorkflowControlId,
                    WorkflowStateId = x.WorkflowStateId,
                    Order = x.Order,
                    CustomImplementation = x.CustomImplementation,
                    AccessMode = x.AccessMode,
                    IsDeleted = x.IsDeleted
                })
                .ToList();

            var workflowStateControlIds = workflowStateControls.Select(x => x.Id).ToList();

            var workflowStateControlAuthorizes = workflowStateControlAuthorizeQuery
                .Where(x => workflowStateControlIds.Contains(x.WorkflowStateControlId))
                .OrderBy(x => x.WorkflowStateControlId)
                .Select(x => new WorkflowStateControlAuthorizeModel
                {
                    Id = x.Id,
                    WorkflowStateControlId = x.WorkflowStateControlId,
                    WorkflowActorId = x.WorkflowActorId,
                    IsDeleted = x.IsDeleted
                })
                .ToList();

            var workflowCommands = workflowCommandQuery
                .Where(x => workflowStateIds.Contains(x.WorkflowStateId))
                .OrderBy(x => x.WorkflowStateId)
                .ThenBy(x => x.Order)
                .Select(x => new WorkflowStateCommandModel
                {
                    Id = x.Id,
                    WorkflowStateId = x.WorkflowStateId,
                    InternalName = x.InternalName,
                    DisplayName = x.DisplayName,
                    NextStateId = x.NextStateId,
                    CustomImplementation = x.CustomImplementation,
                    IsDeleted = x.IsDeleted,
                    Description = x.Description,
                    VisibilityCustomScriptFunction = x.VisibilityCustomScriptFunction,
                    ActionCustomScriptFunction = x.ActionCustomScriptFunction,
                    WorkflowTaskAction = x.WorkflowTaskAction,
                    Order = x.Order
                })
                .ToList();

            var workflowCommandIds = workflowCommands.Select(x => x.Id).ToList();

            var workflowCommandAuthorizes = workflowCommandAuthorizeQuery
                .Where(x => workflowCommandIds.Contains(x.WorkflowStateCommandId))
                .OrderBy(x => x.WorkflowStateCommandId)
                .Select(x => new WorkflowStateCommandAuthorizeModel
                {
                    Id = x.Id,
                    WorkflowStateCommandId = x.WorkflowStateCommandId,
                    WorkflowActorId = x.WorkflowActorId,
                    IsDeleted = x.IsDeleted
                })
                .ToList();

            var workflowStateTasks = workflowStateTaskQuery
                .Where(x => workflowStateIds.Contains(x.WorkflowStateId))
                .OrderBy(x => x.WorkflowStateId)
                .ThenBy(x => x.Name)
                .Select(x => new WorkflowStateTaskModel
                {
                    Id = x.Id,
                    WorkflowStateId = x.WorkflowStateId,
                    Name = x.Name,
                    UrlForDetail = x.UrlForDetail,
                    RequiredAction = x.RequiredAction,
                    CustomImplementation = x.CustomImplementation,
                    IsDeleted = x.IsDeleted,
                    Description = x.Description
                })
                .ToList();

            var workflowStateTaskIds = workflowStateTasks.Select(x => x.Id).ToList();

            var workflowStateTaskAuthorizes = workflowStateTaskAuthorizeQuery
                .Where(x => workflowStateTaskIds.Contains(x.WorkflowStateTaskId))
                .OrderBy(x => x.WorkflowStateTaskId)
                .Select(x => new WorkflowStateTaskAuthorizeModel
                {
                    Id = x.Id,
                    WorkflowStateTaskId = x.WorkflowStateTaskId,
                    WorkflowActorId = x.WorkflowActorId,
                    IsDeleted = x.IsDeleted
                })
                .ToList();

            var workflowStateEmails = workflowStateEmailQuery
                .Where(x => workflowStateIds.Contains(x.WorkflowStateId))
                .OrderBy(x => x.WorkflowStateId)
                .ThenBy(x => x.Name)
                .Select(x => new WorkflowStateEmailModel
                {
                    Id = x.Id,
                    WorkflowStateId = x.WorkflowStateId,
                    Name = x.Name,
                    Subject = x.Subject,
                    Body = x.Body,
                    EmailTemplateId = x.EmailTemplateId,
                    CustomImplementation = x.CustomImplementation,
                    IsDeleted = x.IsDeleted,
                    Description = x.Description
                })
                .ToList();

            var workflowStateEmailIds = workflowStateEmails.Select(x => x.Id).ToList();

            var workflowStateEmailAuthorizes = workflowStateEmailAuthorizeQuery
                .Where(x => workflowStateEmailIds.Contains(x.WorkflowStateEmailId))
                .OrderBy(x => x.WorkflowStateEmailId)
                .Select(x => new WorkflowStateEmailAuthorizeModel
                {
                    Id = x.Id,
                    WorkflowStateEmailId = x.WorkflowStateEmailId,
                    WorkflowActorId = x.WorkflowActorId,
                    IsDeleted = x.IsDeleted,
                    Type = x.Type
                })
                .ToList();

            var workflowActors = workflowActorQuery
                .Where(t => request.WorkflowConfigurationIds.Contains(t.WorkflowConfigurationId))
                .OrderBy(t => t.WorkflowConfigurationId).Select(t => new WorkflowActorModel
                {
                    Name = t.Name,
                    CustomImplementation = t.CustomImplementation,
                    Id = t.Id,
                    IsDeleted = t.IsDeleted,
                    Description = t.Description,
                    ParameterValue = t.ParameterValue,
                    RoleId = t.RoleId,
                    WorkflowConfigurationId = t.WorkflowConfigurationId
                }).ToList();

            var workflowParameters = workflowParameterQuery
                .Where(t => request.WorkflowConfigurationIds.Contains(t.WorkflowConfigurationId))
                .OrderBy(t => t.WorkflowConfigurationId).Select(t => new WorkflowParameterModel()
                {
                    Name = t.Name,
                    CustomImplementation = t.CustomImplementation,
                    Id = t.Id,
                    IsDeleted = t.IsDeleted,
                    Description = t.Description,
                    WorkflowConfigurationId = t.WorkflowConfigurationId
                }).ToList();

            return new WorkflowExportModel
            {
                WorkflowConfigurations = workflowConfigurations,
                WorkflowControls = workflowControls,
                WorkflowStates = workflowStates,
                WorkflowStateControls = workflowStateControls,
                WorkflowStateControlAuthorizes = workflowStateControlAuthorizes,
                WorkflowCommands = workflowCommands,
                WorkflowCommandAuthorizes = workflowCommandAuthorizes,
                WorkflowStateTasks = workflowStateTasks,
                WorkflowStateTaskAuthorizes = workflowStateTaskAuthorizes,
                WorkflowStateEmails = workflowStateEmails,
                WorkflowStateEmailAuthorizes = workflowStateEmailAuthorizes,
                WorkflowActors = workflowActors,
                WorkflowParameters = workflowParameters
            };
        }
    }
}