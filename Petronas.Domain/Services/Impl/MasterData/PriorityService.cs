using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.Priority;
using Petronas.Domain.ViewModel.MasterData;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class PriorityService : BaseService, IPriorityService
    {
        #region Constructor

        public PriorityService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        #endregion

        #region Methods

        /// <summary>
        ///     <inheritdoc />
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<PaginatedResult<PriorityViewModel>> SearchAsync(SearchCommand request)
        {
            return commandProcessor.ProcessAsync<SearchCommand, PaginatedResult<PriorityViewModel>>(request);
        }

        /// <summary>
        ///     <inheritdoc />
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<bool> AddAsync(CreatePriorityCommand request)
        {
            return commandProcessor.ProcessAsync<CreatePriorityCommand, bool>(request);
        }

        /// <summary>
        ///     <inheritdoc />
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<bool> UpdateAsync(UpdatePriorityCommand request)
        {
            return commandProcessor.ProcessAsync<UpdatePriorityCommand, bool>(request);
        }

        /// <summary>
        /// <inheritdoc />
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public virtual Task<PriorityViewModel> GetAsync(GetByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, PriorityViewModel>(request);
        }

        /// <summary>
        /// <inheritdoc />
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<bool> DeletePriorityAsync(DeletePriorityByIdCommand request)
        {
            return commandProcessor.ProcessAsync<DeletePriorityByIdCommand, bool>(request);
        }

        #endregion
    }
}