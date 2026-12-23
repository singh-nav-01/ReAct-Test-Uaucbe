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
    public class CreateWorkflowStateTaskHandler : BaseHandler, ICommandHandler<CreateWorkflowStateTaskCommand, WorkflowStateTaskViewModel>
    {
        public CreateWorkflowStateTaskHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        public async Task<WorkflowStateTaskViewModel> ExecuteAsync(CreateWorkflowStateTaskCommand request)
        {
            //validate
            var exist = await unitOfWork.WorkflowStateTaskRepository.GetQuery()
                .AnyAsync(m => m.WorkflowStateId == request.WorkflowStateId &&
                               m.Name == request.Name);

            if (exist)
                throw new ArgumentException(Constant.ErrorFromServer + "This Workflow State Task already exists.");
            var entity = new Model.Entities.Workflow.WorkflowStateTask
            {
                WorkflowStateId = request.WorkflowStateId,
                Name = request.Name,
                Description = request.Description,
                UrlForDetail = request.UrlForDetail,
                RequiredAction = request.RequiredAction,
                CustomImplementation = request.CustomImplementation
            };

            unitOfWork.WorkflowStateTaskRepository.Add(entity);

            //Add WorkflowStateTaskAuthorize
            if (request.WorkflowActorIds != null &&
                request.WorkflowActorIds.Any())
            {
                foreach (var item in request.WorkflowActorIds)
                {
                    var wflTaskAuthor = new Model.Entities.Workflow.WorkflowStateTaskAuthorize
                    {
                        WorkflowActorId = item,
                        WorkflowStateTaskId = entity.Id
                    };
                    unitOfWork.WorkflowStateTaskAuthorizeRepository.Add(wflTaskAuthor);
                }
            }



            await unitOfWork.SaveChangesAsync();

            return new WorkflowStateTaskViewModel
            {
                Id = entity.Id,
                WorkflowStateId = entity.WorkflowStateId,
                Name = entity.Name,
                Description = entity.Description,
                UrlForDetail = entity.UrlForDetail,
                RequiredAction = entity.RequiredAction,
                CustomImplementation = entity.CustomImplementation
                //TODO: need to update
            };
        }
    }
}
