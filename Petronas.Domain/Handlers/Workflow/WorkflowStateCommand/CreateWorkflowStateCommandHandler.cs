using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowStateCommand;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateCommand;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowStateCommand
{
    public class CreateWorkflowStateCommandHandler : BaseHandler, ICommandHandler<CreateWorkflowStateCommandCommand, WorkflowStateCommandViewModel>
    {
        public CreateWorkflowStateCommandHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        public async Task<WorkflowStateCommandViewModel> ExecuteAsync(CreateWorkflowStateCommandCommand request)
        {
            //validate
            var exist = await unitOfWork.WorkflowStateCommandRepository.GetQuery()
                .AnyAsync(m => m.WorkflowStateId == request.WorkflowStateId &&
                               m.InternalName == request.InternalName);

            if (exist)
                throw new ArgumentException(Constant.ErrorFromServer + "This Workflow State Command already exists.");

            var entity = new Model.Entities.Workflow.WorkflowStateCommand
            {
                InternalName = request.InternalName,
                DisplayName = request.DisplayName,
                Description = request.Description,
                VisibilityCustomScriptFunction = request.VisibilityCustomScriptFunction,
                Order = request.Order,
                NextStateId = request.NextStateId,
                ActionCustomScriptFunction = request.ActionCustomScriptFunction,
                WorkflowTaskAction = request.WorkflowTaskAction,
                CustomImplementation = request.CustomImplementation,
                WorkflowStateId = request.WorkflowStateId,
                IsAllowPermissionChecking = request.IsAllowPermissionChecking
            };

            unitOfWork.WorkflowStateCommandRepository.Add(entity);

            if (request.WorkflowActorIds != null &&
                request.WorkflowActorIds.Any())
            {
                foreach (var item in request.WorkflowActorIds)
                {
                    var wflCommandAuthorize = new Model.Entities.Workflow.WorkflowStateCommandAuthorize
                    {
                        WorkflowActorId = item,
                        WorkflowStateCommandId = entity.Id
                    };
                    unitOfWork.WorkflowStateCommandAuthorizeRepository.Add(wflCommandAuthorize);
                }
            }

            await unitOfWork.SaveChangesAsync();

            return new WorkflowStateCommandViewModel
            {
                Id = entity.Id,
                InternalName = entity.InternalName,
                DisplayName = entity.DisplayName,
                Description = entity.Description,
                VisibilityCustomScriptFunction = entity.VisibilityCustomScriptFunction,
                Order = entity.Order,
                NextStateId = entity.NextStateId,
                ActionCustomScriptFunction = entity.ActionCustomScriptFunction,
                WorkflowTaskAction = entity.WorkflowTaskAction,
                CustomImplementation = entity.CustomImplementation,
                WorkflowStateId = entity.WorkflowStateId
            };
        }
    }
}
