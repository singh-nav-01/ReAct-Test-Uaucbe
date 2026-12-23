using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.UAUC;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC.UaucReportOtherObserver
{
    public class SearchUaucOtherObserverHandler : BaseHandler, ICommandHandler<SearchOtherObserverCommand, PaginatedResult<UaucOtherObserverViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;

        public SearchUaucOtherObserverHandler(IPetronasUnitOfWork unitOfWork,
            IApplicationSignInManager signInManager) :
                base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public PaginatedResult<UaucOtherObserverViewModel> Execute(
           SearchOtherObserverCommand request)
        {
            throw new System.NotImplementedException();
        }
        public async Task<PaginatedResult<UaucOtherObserverViewModel>> ExecuteAsync(
           SearchOtherObserverCommand request)
        {
            var pageIndex = request.PageNumber;
            var query = unitOfWork.UAUCReportOtherObserverRepository.GetQuery();
            var user = unitOfWork.UserRepository.GetQuery();

            if (request.UaucReportId.HasValue)
            {
                query = query.Where(c => c.UAUCReportId == request.UaucReportId);
            }

            //Search

            var joinedQuery = from q in query
                              join d in unitOfWork.MDLocationRepository.GetQuery(true)
                                on q.DepartmentId equals d.Id into otherDepsTemp
                              from otherDeps in otherDepsTemp.DefaultIfEmpty()
                              .OrderBy(q => q.InsertedAt)
                              select new UaucOtherObserverViewModel
                              {
                                  Id = q.Id,
                                  UserName = q.UserName,
                                  IsRegisterUser = q.IsRegisterUser ? "Yes" : "No",
                                  DepartmentName = otherDeps.Name
                              };

            var lstResult = await joinedQuery.ToListAsync();

            foreach (var item in lstResult)
            {
                if (item.UserId != null)
                {
                    item.UserName = user.Where(u => u.Id == item.UserId).FirstOrDefault().UserName;
                }
            }

            var totalCount = await joinedQuery.CountAsync();
            //Order
            if (string.IsNullOrEmpty(request.OrderBy))
            {
                joinedQuery = joinedQuery.OrderBy(o => o.UserName);
            }
            else
            {
                joinedQuery = joinedQuery.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }

            var result = lstResult.Skip(pageIndex * request.PageSize)
                .Take(request.PageSize);

            return new PaginatedResult<UaucOtherObserverViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}
