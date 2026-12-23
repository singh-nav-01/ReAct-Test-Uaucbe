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
    public class SearchUaucOtherEndorserReportHandler : BaseHandler,
        ICommandHandler
            <SearchUAUCOtherEndorserReportCommand, PaginatedResult<UaucOtherEndorserReportViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;

        public SearchUaucOtherEndorserReportHandler(IPetronasUnitOfWork unitOfWork,
            IApplicationSignInManager signInManager) :
                base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public PaginatedResult<UaucOtherEndorserReportViewModel> Execute(
            SearchUAUCOtherEndorserReportCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<PaginatedResult<UaucOtherEndorserReportViewModel>> ExecuteAsync(
            SearchUAUCOtherEndorserReportCommand request)
        {
            var pageIndex = request.PageNumber;
            var query = unitOfWork.UAUCReportOtherEndorserRepository.GetQuery();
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
                              select new UaucOtherEndorserReportViewModel
                              {
                                  Id = q.Id,
                                  UserName = u.UserName,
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

            return new PaginatedResult<UaucOtherEndorserReportViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}
