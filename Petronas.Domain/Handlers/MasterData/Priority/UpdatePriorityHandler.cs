using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.Priority;
using System;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.Priority
{
    public class UpdatePriorityHandler : BaseHandler, ICommandHandler<UpdatePriorityCommand, bool>
    {
        public UpdatePriorityHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        public bool Execute(UpdatePriorityCommand request)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Update priority using specific information.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<bool> ExecuteAsync(UpdatePriorityCommand request)
        {
            var entity = await unitOfWork.PriorityRepository.GetQuery(true).FirstOrDefaultAsync(m => m.Id == request.Id);
            if (entity == null) return false;  //no entity found

            //update data
            entity.Description = request.Description;
            entity.Name = request.Name;
            entity.Duration = request.Duration;
            entity.DurationCategory = request.DurationCategory;
            entity.IsActive = request.IsActive;

            unitOfWork.PriorityRepository.Update(entity);
            await unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}