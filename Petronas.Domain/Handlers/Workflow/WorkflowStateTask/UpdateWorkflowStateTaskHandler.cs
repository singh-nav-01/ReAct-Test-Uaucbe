using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowStateTask;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateTask;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowStateTask
{
    public class UpdateWorkflowStateTaskHandler : BaseHandler, ICommandHandler<UpdateWorkflowStateTaskCommand, WorkflowStateTaskDetailViewModel>
    {
        private readonly IComponentContext _componentContext;
        public UpdateWorkflowStateTaskHandler(IComponentContext container, IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _componentContext = container;
        }

        public async Task<WorkflowStateTaskDetailViewModel> ExecuteAsync(UpdateWorkflowStateTaskCommand request)
        {
            var entity = await unitOfWork.WorkflowStateTaskRepository.GetQuery().SingleOrDefaultAsync(i => i.Id == request.Id);

            if (entity == null)
            {
                return null;  //no entity found
            }

            //validate
            var exist = await unitOfWork.WorkflowStateTaskRepository.GetQuery()
                .AnyAsync(m => m.WorkflowStateId == entity.WorkflowStateId
                               && m.Name == request.Name
                               && m.Id != request.Id);
            if (exist)
            {
                throw new ArgumentException(Constant.ErrorFromServer + "This Workflow State Task already exists.");
            }

            entity.WorkflowStateId = request.WorkflowStateId;
            entity.Name = request.Name;
            entity.Description = request.Description;
            entity.UrlForDetail = request.UrlForDetail;
            entity.RequiredAction = request.RequiredAction;
            entity.CustomImplementation = request.CustomImplementation;

            unitOfWork.WorkflowStateTaskRepository.Update(entity);

            var wflAuthorDeletes = unitOfWork.WorkflowStateTaskAuthorizeRepository.GetQuery().Where(c =>
                !request.WorkflowActorIds.Contains(c.WorkflowActorId) && c.WorkflowStateTaskId == entity.Id);
            //delete
            foreach (var item in wflAuthorDeletes)
            {
                unitOfWork.WorkflowStateTaskAuthorizeRepository.Delete(item);
            }

            //add
            foreach (var item in request.WorkflowActorIds)
            {
                var wflTaskAuthor = unitOfWork.WorkflowStateTaskAuthorizeRepository.GetQuery()
                    .FirstOrDefault(
                        c => c.WorkflowActorId == item && c.WorkflowStateTaskId == entity.Id);
                if (wflTaskAuthor == null)
                {
                    var addwflTaskAuthor = new Model.Entities.Workflow.WorkflowStateTaskAuthorize
                    {
                        WorkflowActorId = item,
                        WorkflowStateTaskId = entity.Id
                    };
                    unitOfWork.WorkflowStateTaskAuthorizeRepository.Add(addwflTaskAuthor);
                }
            }

            await unitOfWork.SaveChangesAsync();

            var result = await unitOfWork.WorkflowStateTaskRepository.GetQuery()
                .Where(i => i.Id == request.Id)
                .Select(wflt => new WorkflowStateTaskDetailViewModel
                {
                    Id = wflt.Id,
                    WorkflowStateId = wflt.WorkflowStateId,
                    Name = wflt.Name,
                    Description = wflt.Description,
                    UrlForDetail = wflt.UrlForDetail,
                    RequiredAction = wflt.RequiredAction,
                    CustomImplementation = wflt.CustomImplementation

                })
                .FirstOrDefaultAsync();

            return result;
        }

    }
}
