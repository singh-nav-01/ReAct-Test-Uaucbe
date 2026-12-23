using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.MasterData;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDActivity
{
    public class SearchActivityHandler : BaseHandler, ICommandHandler<SearchCommand, PaginatedResult<MDActivityViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;
        public SearchActivityHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<PaginatedResult<MDActivityViewModel>> ExecuteAsync(SearchCommand request)
        {
            var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();
            var query = unitOfWork.MDActivityRepository.GetQuery(true)
                .Where(x => x.MDEnterpriseId == opuId);

            if (!string.IsNullOrWhiteSpace(request.Keyword))
                query = query.Where(c => c.Name.Contains(request.Keyword));

            if (request.IsActive.HasValue)
                query = query.Where(c => c.IsActive == request.IsActive.Value);

            if (request.Name != null)
            {
                query = query.Where(c => c.Name.Contains(request.Name));
            }

            var q = query.Select(m =>
                        new MDActivityViewModel
                        {
                            Id = m.Id,
                            Activity = m.Name,
                            TypeLevel = m.TypeLevel,
                            Description = m.Description,
                            UpdatedAt = m.UpdatedAt,
                            UpdatedBy = m.UpdatedBy.DisplayName,
                            IsActive = m.IsActive
                        });

            var totalCount = q.Count();

            if (!string.IsNullOrEmpty(request.OrderBy))
                q = q.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                q = q.OrderBy(o => o.Activity);

            var results = q.Skip(request.PageNumber * request.PageSize).Take(request.PageSize).ToList();

            return new PaginatedResult<MDActivityViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                results);
        }
    }
}
