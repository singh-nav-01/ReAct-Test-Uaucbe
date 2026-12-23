using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.MDLocation;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDLocation
{
    public class LocationDateTimeJobHandler : BaseHandler, ICommandHandler<LocationDateTimeJobCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        public LocationDateTimeJobHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<bool> ExecuteAsync(LocationDateTimeJobCommand request)
        {
            try
            {
                var locations = await unitOfWork.MDLocationRepository.GetQuery(true)
                                    .Where(c => c.StartDate.HasValue || c.EndDate.HasValue).ToListAsync();
                var dt = DateTime.Now;
                foreach (var location in locations)
                {
                    try
                    {
                        if (location.StartDate.HasValue && location.EndDate.HasValue)
                        {
                            if (dt >= location.StartDate && dt <= location.EndDate)
                            {
                                location.IsActive = true;
                            }
                            else
                            {
                                location.IsActive = false;
                            }
                        }
                        else if (location.StartDate.HasValue)
                        {
                            if (dt >= location.StartDate)
                            {
                                location.IsActive = true;
                            }
                            else
                            {
                                location.IsActive = false;
                            }
                        }
                        else if (location.EndDate.HasValue)
                        {
                            if (dt <= location.EndDate)
                            {
                                location.IsActive = true;
                            }
                            else
                            {
                                location.IsActive = false;
                            }
                        }

                        unitOfWork.MDLocationRepository.UpdateWithoutLog(location);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
                await unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
