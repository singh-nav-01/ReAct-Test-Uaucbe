using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowActor;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.Workflow.WorkflowActor;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowActor
{
    public class SearchWorkflowActorHandler : BaseHandler, ICommandHandler<SearchWorkflowActorCommand, PaginatedResult<WorkflowActorViewModel>>
    {
        public SearchWorkflowActorHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {

        }

        public async Task<PaginatedResult<WorkflowActorViewModel>> ExecuteAsync(SearchWorkflowActorCommand request)
        {
            var pageIndex = request.PageNumber;

            var workflowActors = unitOfWork.WorkflowActorRepository.GetQuery();
            var roles = unitOfWork.RoleRepository.GetQuery();

            workflowActors = workflowActors.Where(d => d.WorkflowConfigurationId == request.WorkflowConfigurationId);

            var joinStatement = from c in workflowActors
                                join p in roles on c.RoleId equals p.Id into ps
                                from p in ps.DefaultIfEmpty()
                                select new
                                {
                                    c.Id,
                                    c.Name,
                                    c.Description,
                                    c.ParameterValue,
                                    c.IsFilterByMdEnterprise,
                                    c.CustomImplementation,
                                    RoleName = p.Name
                                };

            var totalCount = await joinStatement.CountAsync();

            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
                joinStatement = joinStatement.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                joinStatement = joinStatement.OrderBy(o => o.Name);

            var result = await joinStatement.Skip(pageIndex * request.PageSize)
                .Take(request.PageSize)
                .Select(m => new WorkflowActorViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    Description = m.Description,
                    RoleName = m.RoleName,
                    IsFilterByMdEnterprise = m.IsFilterByMdEnterprise,
                    ParameterValue = m.ParameterValue,
                    CustomImplementation = m.CustomImplementation
                })
                .ToListAsync();

            return new PaginatedResult<WorkflowActorViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}
