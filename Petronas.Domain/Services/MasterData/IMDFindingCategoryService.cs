using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.MDFindingCategory;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.MasterData
{
    public interface IMDFindingCategoryService
    {
        #region Methods

        /// <summary>
        /// Get finding category by searching for its id.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<MDFindingCategoryViewModel> GetAsync(GetFindingCategoryByIdCommand request);

        /// <summary>
        /// Search for finding category using specific conditions.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PaginatedResult<MDFindingCategoryViewModel>> SearchAsync(SearchCommand request);

        /// <summary>
        /// Create finding category using specific information.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<bool> CreateAsync(CreateMDFindingCategoryCommand request);

        /// <summary>
        /// Update finding catgory using specific information.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<bool> UpdateAsync(UpdateMDFindingCategoryCommand request);

        #endregion
    }
}