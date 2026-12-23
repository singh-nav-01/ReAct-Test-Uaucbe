using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData;
using System;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDFiveStarRating
{
    public class CreateMDFiveStarRatingHandler : BaseHandler, ICommandHandler<CreateMDFiveStarRatingCommand, bool>
    {
        public CreateMDFiveStarRatingHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }
        public async Task<bool> ExecuteAsync(CreateMDFiveStarRatingCommand request)
        {
            var mdFiveRateQuery = unitOfWork.MDFiveStarRatingRepository.GetQuery(true);

            var duplicateName = await mdFiveRateQuery.Where(x => x.Name.ToLower() == request.Name.ToLower()).AnyAsync();

            if (duplicateName)
                throw new ArgumentException(Constant.ErrorFromServer + $"This survey title {request.Name} is already exists.");

            var tenant = await unitOfWork.MDFiveStarTenantRepository.GetQuery(x => x.Id == request.TenantId)
                                .FirstOrDefaultAsync();

            if (tenant == null)
                throw new ArgumentException(Constant.ErrorFromServer + "Product name is not exists.");

            mdFiveRateQuery = mdFiveRateQuery.Where(x => x.MDFiveStarTenantId == tenant.Id);

            var checkDuplicateDate = await mdFiveRateQuery
                .Where(x => x.StartDate == request.StartDate && x.EndDate == request.EndDate)
                .AnyAsync();

            if (checkDuplicateDate)
                throw new ArgumentException(Constant.ErrorFromServer + $"A survey {request.Name} with the same From Date and To Date exists");

            if (request.StartDate > request.EndDate)
                throw new ArgumentException(Constant.ErrorFromServer + "Please input End Date greater than Start Date");

            var checkExistsDate = await mdFiveRateQuery
                .Where(x => (request.StartDate >= EntityFunctions.TruncateTime(x.StartDate)
                                && request.StartDate <= EntityFunctions.TruncateTime(x.EndDate))

                            || (request.EndDate >= EntityFunctions.TruncateTime(x.StartDate)
                                && request.EndDate <= EntityFunctions.TruncateTime(x.EndDate))

                            || (EntityFunctions.TruncateTime(x.StartDate) >= request.StartDate
                                 && EntityFunctions.TruncateTime(x.StartDate) <= request.EndDate)

                            || (EntityFunctions.TruncateTime(x.EndDate) >= request.StartDate
                                && EntityFunctions.TruncateTime(x.EndDate) <= request.EndDate)
                       )
                .AnyAsync();

            if (checkExistsDate)
                throw new ArgumentException(Constant.ErrorFromServer + "Survey is not able to be created. There is existing survey with conflicting date");

            var maxRunningNumber = 1;

            if (mdFiveRateQuery.Any())
                maxRunningNumber = await mdFiveRateQuery.MaxAsync(x => x.RunningNumber) + 1;

            var entity = new Petronas.Model.Entities.MasterData.MDFiveStarRating()
            {
                Name = request.Name,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                IsActive = request.IsActive,
                RunningNumber = maxRunningNumber,
                MDFiveStarTenantId = tenant.Id,
                ReferenceNumber = $"{tenant.TenantName.ToUpper()}/SURVEY/{DateTime.Now.Year}/{maxRunningNumber}"
            };

            unitOfWork.MDFiveStarRatingRepository.Add(entity);

            await unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
