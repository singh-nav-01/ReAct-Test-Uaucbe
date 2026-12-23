using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface IMDFiveStarRatingService
    {
        Task<bool> CreateAsync(CreateMDFiveStarRatingCommand request);
        Task<bool> UpdateAsync(UpdateMDFiveStarRatingCommand request);
        Task<MDFiveStarRatingViewModel> GetByIdAsync(GetByIdCommand request);
        Task<PaginatedResult<MDFiveStarRatingViewModel>> SearchAsync(SearchMDFiveStarRatingCommand request);
        Task<bool> DeleteByIdAsync(DeleteMDFiveStarRatingByIdCommand request);

    }
}
