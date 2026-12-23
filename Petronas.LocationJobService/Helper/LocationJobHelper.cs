using Petronas.Data;
using Petronas.Data.Infrastructure;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.LocationJobService
{
    public class LocationJobHelper
    {

        private IPetronasUnitOfWork _unitOfWork;

        public IPetronasUnitOfWork UnitOfWork
        {
            get
            {
                if (_unitOfWork == null)
                {
                    _unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), new UserIdentityForBackgroundJob());
                }
                return _unitOfWork;
            }
        }


        public LocationJobHelper()
        {

        }

        public async Task UpdateLocationJob()
        {
            await LocationJob();
        }

        private async Task LocationJob()
        {
            try
            {
                var locations = await UnitOfWork.MDLocationRepository.GetQuery(true)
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

                        UnitOfWork.MDLocationRepository.UpdateWithoutLog(location);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
                await UnitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
