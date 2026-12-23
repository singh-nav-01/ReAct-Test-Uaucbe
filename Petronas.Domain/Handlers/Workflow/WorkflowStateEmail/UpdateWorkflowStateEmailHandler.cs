using Autofac;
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
    public class UpdateWorkflowStateEmailHandler : BaseHandler, ICommandHandler<UpdateWorkflowStateEmailCommand, WorkflowStateEmailDetailViewModel>
    {
        private readonly IComponentContext _componentContext;
        public UpdateWorkflowStateEmailHandler(IComponentContext container, IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _componentContext = container;
        }

        public async Task<WorkflowStateEmailDetailViewModel> ExecuteAsync(UpdateWorkflowStateEmailCommand request)
        {
            var entity = await unitOfWork.WorkflowStateEmailRepository.GetQuery().SingleOrDefaultAsync(i => i.Id == request.Id);

            if (entity == null)
            {
                return null;  //no entity found
            }

            //validate
            var exist = await unitOfWork.WorkflowStateEmailRepository.GetQuery()
                .AnyAsync(m => m.WorkflowStateId == entity.WorkflowStateId
                               && m.Name == request.Name
                               && m.Id != request.Id);
            if (exist)
            {
                throw new ArgumentException(Constant.ErrorFromServer + "This Workflow State Email already exists.");
            }

            entity.WorkflowStateId = request.WorkflowStateId;
            entity.Name = request.Name;
            entity.Description = request.Description;
            entity.Subject = request.Subject;
            entity.Body = request.Body;
            entity.CustomImplementation = request.CustomImplementation;
            if (request.EmailTemplateId != null && request.EmailTemplateId != Guid.Empty)
            {
                entity.EmailTemplateId = request.EmailTemplateId;
            }

            //delete to
            unitOfWork.WorkflowStateEmailRepository.Update(entity);

            var wflAuthorDeletes = unitOfWork.WorkflowStateEmailAuthorizeRepository.GetQuery().Where(c =>
                !request.WorkflowActorIds.Contains(c.WorkflowActorId) && c.WorkflowStateEmailId == entity.Id && c.Type == WorkflowEmailAuthorizeType.To);
            foreach (var item in wflAuthorDeletes)
            {
                unitOfWork.WorkflowStateEmailAuthorizeRepository.Delete(item);
            }
            //add to
            foreach (var item in request.WorkflowActorIds)
            {
                var wflTaskAuthor = unitOfWork.WorkflowStateEmailAuthorizeRepository.GetQuery()
                    .FirstOrDefault(
                        c => c.WorkflowActorId == item && c.WorkflowStateEmailId == entity.Id && c.Type == WorkflowEmailAuthorizeType.To);
                if (wflTaskAuthor == null)
                {
                    var addwflTaskAuthor = new Model.Entities.Workflow.WorkflowStateEmailAuthorize
                    {
                        WorkflowActorId = item,
                        WorkflowStateEmailId = entity.Id,
                        Type = WorkflowEmailAuthorizeType.To
                    };
                    unitOfWork.WorkflowStateEmailAuthorizeRepository.Add(addwflTaskAuthor);
                }
            }

            //delete cc
            var wflAuthorCcDeletes = unitOfWork.WorkflowStateEmailAuthorizeRepository.GetQuery().Where(c =>
                !request.WorkflowActorCcIds.Contains(c.WorkflowActorId) && c.WorkflowStateEmailId == entity.Id && c.Type == WorkflowEmailAuthorizeType.Cc);
            foreach (var item in wflAuthorCcDeletes)
            {
                unitOfWork.WorkflowStateEmailAuthorizeRepository.Delete(item);
            }
            //add cc
            foreach (var item in request.WorkflowActorCcIds)
            {
                var wflTaskAuthor = unitOfWork.WorkflowStateEmailAuthorizeRepository.GetQuery()
                    .FirstOrDefault(
                        c => c.WorkflowActorId == item && c.WorkflowStateEmailId == entity.Id && c.Type == WorkflowEmailAuthorizeType.Cc);
                if (wflTaskAuthor == null)
                {
                    var addwflTaskAuthor = new Model.Entities.Workflow.WorkflowStateEmailAuthorize
                    {
                        WorkflowActorId = item,
                        WorkflowStateEmailId = entity.Id,
                        Type = WorkflowEmailAuthorizeType.Cc
                    };
                    unitOfWork.WorkflowStateEmailAuthorizeRepository.Add(addwflTaskAuthor);
                }
            }

            await unitOfWork.SaveChangesAsync();

            var result = await unitOfWork.WorkflowStateEmailRepository.GetQuery()
                .Where(i => i.Id == request.Id)
                .Select(wfle => new WorkflowStateEmailDetailViewModel
                {
                    Id = wfle.Id,
                    WorkflowStateId = wfle.WorkflowStateId,
                    Name = wfle.Name,
                    Description = wfle.Description,
                    Subject = wfle.Subject,
                    Body = wfle.Body,
                    CustomImplementation = wfle.CustomImplementation,
                    EmailTemplateId = wfle.EmailTemplateId
                })
                .FirstOrDefaultAsync();

            return result;
        }

    }
}
