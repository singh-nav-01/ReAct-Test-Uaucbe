using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.Priority;
using Petronas.Domain.ViewModel.MasterData;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface IPriorityService
    {
        #region Methods

        /// <summary>
        ///     Search for priorities using information from command.
        /// </summary>
        /// <returns></returns>
        Task<PaginatedResult<PriorityViewModel>> SearchAsync(SearchCommand request);

        /// <summary>
        ///     Add priority to system asynchronously.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<bool> AddAsync(CreatePriorityCommand request);

        /// <summary>
        ///     Update priority using specific information.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<bool> UpdateAsync(UpdatePriorityCommand request);

        /// <summary>
        ///     Get priority using its id.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PriorityViewModel> GetAsync(GetByIdCommand request);

        /// <summary>
        ///     Delete priorities  by searching for id.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<bool> DeletePriorityAsync(DeletePriorityByIdCommand request);

        #endregion
    }
}