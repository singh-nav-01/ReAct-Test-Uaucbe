using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.Priority;
using System;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.Priority
{
    public class CreatePriorityHandler : BaseHandler, ICommandHandler<CreatePriorityCommand, bool>
    {
        #region Constructor

        public CreatePriorityHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        #endregion

        #region Mehtods

        public bool Execute(CreatePriorityCommand request)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// Add priority into system asynchronously.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<bool> ExecuteAsync(CreatePriorityCommand request)
        {
            var hasPriorityDuplicated = await unitOfWork.PriorityRepository
                .GetQuery(true)
                .AnyAsync(x => x.Name == request.Name);

            if (hasPriorityDuplicated)
            {
                throw new ArgumentException($"The priority name already exists.");
            }

            var priority = new Model.Entities.Priority();
            priority.Id = Guid.NewGuid();
            priority.Description = request.Description;
            priority.Name = request.Name;
            priority.IsActive = request.IsActive;
            priority.DurationCategory = request.DurationCategory;
            priority.Status = priority.IsActive ? Constant.STATUS_ACTIVE : Constant.STATUS_INACTIVE;
            priority.Duration = request.Duration;
            unitOfWork.PriorityRepository.Add(priority);
            await unitOfWork.SaveChangesAsync();



            return true;
        }

        #endregion
    }
}