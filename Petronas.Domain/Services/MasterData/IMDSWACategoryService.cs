using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.MDSWACategory;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.MasterData
{
    public interface IMdswaCategoryService
    {
        #region Methods

        /// <summary>
        /// Get finding category by searching for its id.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<MdswaCategoryViewModel> GetAsync(GetSwaCategoryByIdCommand request);

        /// <summary>
        /// Search for finding category using specific conditions.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PaginatedResult<MdswaCategoryViewModel>> SearchAsync(SearchCommand request);

        /// <summary>
        /// Create finding category using specific information.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<bool> CreateAsync(CreateMDSwaCategoryCommand request);

        /// <summary>
        /// Update finding catgory using specific information.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<bool> UpdateAsync(UpdateMDSwaCategoryCommand request);

        #endregion
    }
}