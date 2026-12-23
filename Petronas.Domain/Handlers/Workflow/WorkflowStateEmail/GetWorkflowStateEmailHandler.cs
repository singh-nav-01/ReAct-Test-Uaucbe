using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateEmail;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowStateEmail
{
    public class GetWorkflowStateEmailHandler : BaseHandler, ICommandHandler<GetByIdCommand, WorkflowStateEmailDetailViewModel>
    {
        private readonly IComponentContext _componentContext;
        public GetWorkflowStateEmailHandler(IComponentContext container, IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
            _componentContext = container;
        }

        public async Task<WorkflowStateEmailDetailViewModel> ExecuteAsync(GetByIdCommand request)
        {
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
                    EmailTemplateId = wfle.EmailTemplateId,
                    WorkflowActorIds = wfle.WorkflowStateEmailAuthorizes.Where(c => c.Type == WorkflowEmailAuthorizeType.To).Select(c => c.WorkflowActorId),
                    WorkflowActorCcIds = wfle.WorkflowStateEmailAuthorizes.Where(c => c.Type == WorkflowEmailAuthorizeType.Cc).Select(c => c.WorkflowActorId)
                })
                .FirstOrDefaultAsync();
            return result;
        }
    }
}
