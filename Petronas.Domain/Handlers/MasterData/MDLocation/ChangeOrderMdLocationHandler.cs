using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.MDLocation;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDLocation
{
    public class ChangeOrderMdLocationHandler : BaseHandler, ICommandHandler<ChangeOrderMdLocationCommand, bool>
    {

        public ChangeOrderMdLocationHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        public async Task<bool> ExecuteAsync(ChangeOrderMdLocationCommand request)
        {
            var currentLocation = await unitOfWork.MDLocationRepository.GetByIdAsync(request.Id);
            if (request.Direction == "UP")
            {
                var previousLocation = await unitOfWork.MDLocationRepository.GetQuery(true)
                    .Where(m => m.LocationParentId == currentLocation.LocationParentId
                                && m.Id != currentLocation.Id
                                && m.Order <= currentLocation.Order)
                    .OrderByDescending(m => m.Order)
                    .ThenByDescending(m => m.Name)
                    .FirstOrDefaultAsync();
                if (previousLocation != null)
                {
                    previousLocation.Order = currentLocation.Order;
                    currentLocation.Order += -1;
                    unitOfWork.MDLocationRepository.Update(currentLocation);
                    unitOfWork.MDLocationRepository.Update(previousLocation);
                    await unitOfWork.SaveChangesAsync();
                    return true;
                }
            }
            else if (request.Direction == "DOWN")
            {
                var nextLocation = await unitOfWork.MDLocationRepository.GetQuery(true)
                    .Where(m => m.LocationParentId == currentLocation.LocationParentId
                                && m.Id != currentLocation.Id
                                && m.Order >= currentLocation.Order)
                    .OrderBy(m => m.Order)
                    .ThenBy(m => m.Name)
                    .FirstOrDefaultAsync();
                if (nextLocation != null)
                {
                    nextLocation.Order = currentLocation.Order;
                    currentLocation.Order += 1;
                    unitOfWork.MDLocationRepository.Update(currentLocation);
                    unitOfWork.MDLocationRepository.Update(nextLocation);
                    await unitOfWork.SaveChangesAsync();
                    return true;
                }
            }

            return false;
        }

    }
}
