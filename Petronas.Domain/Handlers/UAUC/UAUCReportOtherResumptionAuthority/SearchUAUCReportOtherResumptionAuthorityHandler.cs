using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.UAUC;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC
{
    public class SearchUAUCReportOtherResumptionAuthorityHandler : BaseHandler,
        ICommandHandler
            <SearchUAUCReportOtherResumptionAuthorityCommand, PaginatedResult<UaucReportOtherResumptionAuthorityViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;

        public SearchUAUCReportOtherResumptionAuthorityHandler(IPetronasUnitOfWork unitOfWork,
            IApplicationSignInManager signInManager) :
                base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public PaginatedResult<UaucReportOtherResumptionAuthorityViewModel> Execute(
            SearchUAUCReportOtherResumptionAuthorityCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<PaginatedResult<UaucReportOtherResumptionAuthorityViewModel>> ExecuteAsync(
            SearchUAUCReportOtherResumptionAuthorityCommand request)
        {
            var pageIndex = request.PageNumber;
            var query = unitOfWork.UAUCReportOtherResumptionAuthorityRepository.GetQuery();
            var user = unitOfWork.UserRepository.GetQuery();

            if (request.UAUCReportId.HasValue)
            {
                query = query.Where(c => c.UAUCReportId == request.UAUCReportId);
            }

            //Search

            var joinedQuery = from q in query
                              join u in user on q.UserId equals u.Id
                              join d in unitOfWork.MDLocationRepository.GetQuery(true)
                                on q.DepartmentId equals d.Id into otherDepsTemp
                              from otherDeps in otherDepsTemp.DefaultIfEmpty()
                              select new UaucReportOtherResumptionAuthorityViewModel
                              {
                                  Id = q.Id,
                                  UserName = u.UserName,
                                  //UserId = u.Id,
                                  Email = u.Email,
                                  DepartmentName = otherDeps.Name
                              };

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

            var result = await joinedQuery.Skip(pageIndex * request.PageSize)
                .Take(request.PageSize).ToListAsync();

            return new PaginatedResult<UaucReportOtherResumptionAuthorityViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}
