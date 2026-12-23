using Autofac;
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
    public class UpdateWorkflowStateCommandHandler : BaseHandler, ICommandHandler<UpdateWorkflowStateCommandCommand, WorkflowStateCommandViewModel>
    {
        private readonly IComponentContext _componentContext;
        public UpdateWorkflowStateCommandHandler(IComponentContext container, IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _componentContext = container;
        }

        public async Task<WorkflowStateCommandViewModel> ExecuteAsync(UpdateWorkflowStateCommandCommand request)
        {
            var entity = await unitOfWork.WorkflowStateCommandRepository.GetQuery().SingleOrDefaultAsync(i => i.Id == request.Id);

            if (entity == null)
            {
                return null;  //no entity found
            }

            //validate
            var exist = await unitOfWork.WorkflowStateCommandRepository.GetQuery()
                .AnyAsync(m => m.WorkflowStateId == entity.WorkflowStateId
                               && m.InternalName == request.InternalName
                               && m.Id != request.Id);
            if (exist)
            {
                throw new ArgumentException(Constant.ErrorFromServer + "This Workflow State Command already exists.");
            }

            entity.InternalName = request.InternalName;
            entity.DisplayName = request.DisplayName;
            entity.Description = request.Description;
            entity.IsAllowPermissionChecking = request.IsAllowPermissionChecking;
            entity.VisibilityCustomScriptFunction = request.VisibilityCustomScriptFunction;
            entity.Order = request.Order;
            entity.NextStateId = request.NextStateId;
            entity.ActionCustomScriptFunction = request.ActionCustomScriptFunction;
            entity.VisibilityCustomScriptFunction = request.VisibilityCustomScriptFunction;

            entity.WorkflowTaskAction = request.WorkflowTaskAction;
            entity.CustomImplementation = request.CustomImplementation;
            entity.WorkflowStateId = request.WorkflowStateId;

            unitOfWork.WorkflowStateCommandRepository.Update(entity);

            var wflAuthorDeletes = unitOfWork.WorkflowStateCommandAuthorizeRepository.GetQuery().Where(c =>
                !request.WorkflowActorIds.Contains(c.WorkflowActorId) && c.WorkflowStateCommandId == entity.Id);
            //delete
            foreach (var item in wflAuthorDeletes)
            {
                unitOfWork.WorkflowStateCommandAuthorizeRepository.Delete(item);
            }

            //add
            foreach (var item in request.WorkflowActorIds)
            {
                var wflCommandAuthor = unitOfWork.WorkflowStateCommandAuthorizeRepository.GetQuery()
                    .FirstOrDefault(
                        c => c.WorkflowActorId == item && c.WorkflowStateCommandId == entity.Id);
                if (wflCommandAuthor == null)
                {
                    var addwflCommandAuthor = new Model.Entities.Workflow.WorkflowStateCommandAuthorize
                    {
                        WorkflowActorId = item,
                        WorkflowStateCommandId = entity.Id
                    };
                    unitOfWork.WorkflowStateCommandAuthorizeRepository.Add(addwflCommandAuthor);
                }
            }

            await unitOfWork.SaveChangesAsync();

            var result = await unitOfWork.WorkflowStateCommandRepository.GetQuery()
                .Where(i => i.Id == request.Id)
                .Select(m => new WorkflowStateCommandViewModel
                {
                    Id = m.Id,
                    InternalName = m.InternalName,
                    DisplayName = m.DisplayName,
                    Description = m.Description,
                    VisibilityCustomScriptFunction = m.VisibilityCustomScriptFunction,
                    Order = m.Order,
                    NextStateId = m.NextStateId,
                    ActionCustomScriptFunction = m.ActionCustomScriptFunction,
                    WorkflowTaskAction = m.WorkflowTaskAction,
                    CustomImplementation = m.CustomImplementation,
                    WorkflowStateId = m.WorkflowStateId
                })
                .FirstOrDefaultAsync();

            return result;
        }

    }
}
