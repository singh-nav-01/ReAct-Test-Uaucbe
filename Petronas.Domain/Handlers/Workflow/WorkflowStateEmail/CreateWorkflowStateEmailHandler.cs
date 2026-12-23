using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowStateEmail;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateEmail;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowStateEmail
{
    public class CreateWorkflowStateEmailHandler : BaseHandler, ICommandHandler<CreateWorkflowStateEmailCommand, WorkflowStateEmailViewModel>
    {
        public CreateWorkflowStateEmailHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        public async Task<WorkflowStateEmailViewModel> ExecuteAsync(CreateWorkflowStateEmailCommand request)
        {
            //validate
            var exist = await unitOfWork.WorkflowStateEmailRepository.GetQuery()
                .AnyAsync(m => m.WorkflowStateId == request.WorkflowStateId &&
                               m.Name == request.Name);

            if (exist)
                throw new ArgumentException(Constant.ErrorFromServer + "This Workflow State Email already exists.");

            var entity = new Model.Entities.Workflow.WorkflowStateEmail
            {
                WorkflowStateId = request.WorkflowStateId,
                Name = request.Name,
                Description = request.Description,
                Subject = request.Subject,
                Body = request.Body,
                CustomImplementation = request.CustomImplementation,
            };
            if (request.EmailTemplateId != null && request.EmailTemplateId != Guid.Empty)
            {
                entity.EmailTemplateId = request.EmailTemplateId;
            }
            unitOfWork.WorkflowStateEmailRepository.Add(entity);

            //Add WorkflowStateEmailAuthorize
            if (request.WorkflowActorIds != null &&
                request.WorkflowActorIds.Any())
            {
                foreach (var item in request.WorkflowActorIds)
                {
                    var wflEmailAuthor = new Model.Entities.Workflow.WorkflowStateEmailAuthorize
                    {
                        WorkflowActorId = item,
                        WorkflowStateEmailId = entity.Id,
                        Type = WorkflowEmailAuthorizeType.To
                    };
                    unitOfWork.WorkflowStateEmailAuthorizeRepository.Add(wflEmailAuthor);
                }
            }

            //Add WorkflowStateEmailAuthorize
            if (request.WorkflowActorCcIds != null &&
                request.WorkflowActorCcIds.Any())
            {
                foreach (var item in request.WorkflowActorCcIds)
                {
                    var wflEmailAuthor = new Model.Entities.Workflow.WorkflowStateEmailAuthorize
                    {
                        WorkflowActorId = item,
                        WorkflowStateEmailId = entity.Id,
                        Type = WorkflowEmailAuthorizeType.Cc
                    };
                    unitOfWork.WorkflowStateEmailAuthorizeRepository.Add(wflEmailAuthor);
                }
            }


            await unitOfWork.SaveChangesAsync();

            return new WorkflowStateEmailViewModel
            {
                Id = entity.Id,
                WorkflowStateId = entity.WorkflowStateId,
                Name = entity.Name,
                Description = entity.Description,
                Subject = entity.Subject,
                Body = entity.Body,
                CustomImplementation = entity.CustomImplementation,
                EmailTemplateId = entity.EmailTemplateId
                //TODO: need to update
            };
        }
    }
}
