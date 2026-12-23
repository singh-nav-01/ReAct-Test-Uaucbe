using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.MasterData;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.TypeOfEmergencyResponse
{
    public class SearchTypeOfEmergencyResponseHandler : BaseHandler, ICommandHandler<SearchCommand, PaginatedResult<MDTypeOfEmergencyResponseViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;
        public SearchTypeOfEmergencyResponseHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<PaginatedResult<MDTypeOfEmergencyResponseViewModel>> ExecuteAsync(SearchCommand request)
        {
            var query = unitOfWork.MDTypeOfEmergencyResponseRepository.GetQuery(true);

            if (string.IsNullOrEmpty(request.OrderBy))
            {
                query = query.OrderByDescending(t => t.InsertedAt);
            }
            else
            {
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }

            var result = await query.Skip(request.PageNumber * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            var data = result.Select(t => new MDTypeOfEmergencyResponseViewModel()
            {
                Id = t.Id,
                Name = t.Name,
                Description = t.Description,
                UpdatedAt = t.UpdatedAt,
                UpdatedBy = t.UpdatedBy.DisplayName,
                IsActive = t.IsActive,
            });


            return new PaginatedResult<MDTypeOfEmergencyResponseViewModel>(request.PageNumber, request.PageSize, query.Count(),
                data);
        }
    }
}
