using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.Workflow.WorkflowActor;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowActor
{
    public class GetWorkflowActorHandler : BaseHandler, ICommandHandler<GetByIdCommand, WorkflowActorViewModel>
    {
        public GetWorkflowActorHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }

        public async Task<WorkflowActorViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var result = await unitOfWork.WorkflowActorRepository.GetQuery()
                .Where(i => i.Id == request.Id)
                .Select(m => new WorkflowActorViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    Description = m.Description,
                    RoleId = m.RoleId,
                    ParameterValue = m.ParameterValue,
                    IsFilterByMdEnterprise = m.IsFilterByMdEnterprise,
                    CustomImplementation = m.CustomImplementation,
                    WorkflowConfigurationId = m.WorkflowConfigurationId
                })
                .FirstOrDefaultAsync();
            return result;
        }
    }
}
