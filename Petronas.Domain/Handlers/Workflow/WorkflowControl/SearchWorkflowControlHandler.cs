using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowControl;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.Workflow.WorkflowControl;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowControl
{
    public class SearchWorkflowControlHandler : BaseHandler, ICommandHandler<SearchWorkflowControlCommand, PaginatedResult<WorkflowControlViewModel>>
    {
        public SearchWorkflowControlHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {

        }

        public async Task<PaginatedResult<WorkflowControlViewModel>> ExecuteAsync(SearchWorkflowControlCommand request)
        {
            var pageIndex = request.PageNumber;

            var controlQuery = unitOfWork.WorkflowControlRepository.GetQuery();

            if (request.WorkflowConfigurationId != Guid.Empty)
            {
                controlQuery = controlQuery.Where(d => d.WorkflowConfigurationId == request.WorkflowConfigurationId);
            }

            var totalCount = await controlQuery.CountAsync();

            var lstTypes = EnumHelper.GetListEnumKeyValue(Constant.EnumConstants.WorkflowControlType).ToList();


            var query = from q in controlQuery.AsEnumerable()
                        join t in lstTypes on q.Type equals t.Key
                        select new WorkflowControlViewModel
                        {
                            Id = q.Id,
                            Name = q.Name,
                            Description = q.Description,
                            TypeName = t.Value,
                            WorkflowConfigurationId = q.WorkflowConfigurationId
                        };


            if (!string.IsNullOrEmpty(request.OrderBy))
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                query = query.OrderBy(o => o.Name);

            var result = query
                .Skip(pageIndex * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            return new PaginatedResult<WorkflowControlViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}
