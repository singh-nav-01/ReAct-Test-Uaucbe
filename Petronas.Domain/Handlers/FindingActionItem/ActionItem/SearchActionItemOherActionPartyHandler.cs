using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.FindingActionItem;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.FindingActionItem;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.FindingActionItem
{
    public class SearchActionItemOherActionPartyHandler : BaseHandler,
        ICommandHandler
            <SearchActionItemOtherActionPartyCommand, PaginatedResult<ActionItemOtherActionPartyViewModel>>
    {
        public SearchActionItemOherActionPartyHandler(IPetronasUnitOfWork unitOfWork,
            IApplicationSignInManager signInManager) :
                base(unitOfWork)
        {
        }

        public PaginatedResult<ActionItemOtherActionPartyViewModel> Execute(
            SearchActionItemOtherActionPartyCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<PaginatedResult<ActionItemOtherActionPartyViewModel>> ExecuteAsync(
            SearchActionItemOtherActionPartyCommand request)
        {
            var pageIndex = request.PageNumber;
            var query = unitOfWork.ActionItemOtherActionPartyRepository.GetQuery();
            var user = unitOfWork.UserRepository.GetQuery();

            if (request.ActionItemId.HasValue)
                query = query.Where(c => c.ActionItemId == request.ActionItemId);
            //Search

            var joinedQuery = from q in query
                              join u in user on q.UserId equals u.Id
                              join d in unitOfWork.MDLocationRepository.GetQuery(true)
                                on q.DepartmentId equals d.Id into otherDepsTemp
                              from otherDeps in otherDepsTemp.DefaultIfEmpty()
                              select new ActionItemOtherActionPartyViewModel
                              {
                                  Id = q.Id,
                                  UserName = u.UserName,
                                  Email = u.Email,
                                  UpdatedAt = q.UpdatedAt,
                                  UpdatedBy = q.UpdatedBy.DisplayName,
                                  IsActive = u.IsActive,
                                  UserId = q.UserId,
                                  DepartmentName = otherDeps.Name
                              };

            var totalCount = await joinedQuery.CountAsync();
            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
                joinedQuery = joinedQuery.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                joinedQuery = joinedQuery.OrderBy(o => o.UserName);

            var result = await joinedQuery.Skip(pageIndex * request.PageSize)
                .Take(request.PageSize).ToListAsync();

            return new PaginatedResult<ActionItemOtherActionPartyViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}
