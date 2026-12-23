using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.MDOrganization;
using Petronas.Domain.ViewModel.MasterData;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.MasterData
{
    public interface IMDOrganizationService
    {
        #region Methods

        /// <summary>
        /// Get organization by searching for its id.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<GetMdOrganizationViewModel> GetAsync(GetOrganizationByIdCommand request);

        /// <summary>
        /// Search for organization using specific conditions.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PaginatedResult<MDOrganizationViewModel>> SearchAsync(SearchMdOrganizationCommand request);

        /// <summary>
        /// Create organization using specific information.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<bool> CreateAsync(CreateMDOrganizationCommand request);

        /// <summary>
        /// Update organization using specific information.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<bool> UpdateAsync(UpdateMdOrganizationCommand request);

        #endregion
    }
}
