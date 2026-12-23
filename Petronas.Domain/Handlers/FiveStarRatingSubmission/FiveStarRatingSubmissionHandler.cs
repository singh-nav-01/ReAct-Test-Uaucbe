using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.ViewModel;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.FiveStarRatingSubmission
{
    public class FiveStarRatingSubmissionHandler : BaseHandler, ICommandHandler<FiveStarRatingSubmissionCommand, AppResult<bool>>
    {
        public FiveStarRatingSubmissionHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        public async Task<AppResult<bool>> ExecuteAsync(FiveStarRatingSubmissionCommand request)
        {
            var validator = await new FiveStarRatingSubmissionValidator().ValidateAsync(request);
            if (!validator.IsValid)
            {
                return AppResult<bool>.Fail(validator.Errors);
            }
            var product = await unitOfWork.MDFiveStarTenantRepository.GetQuery(x => x.TenantName.ToLower() == request.ProductName.ToLower()).FirstOrDefaultAsync();

            if (product is null)
                throw new ArgumentException(Constant.ErrorFromServer + $"This product name {request.ProductName} is not exists.");
            var currentDate = DateTime.Now.Date;

            var currentCampaign = await unitOfWork.MDFiveStarRatingRepository.GetQuery()
                                    .Where(x => currentDate >= x.StartDate
                                                && currentDate <= x.EndDate
                                                && x.MDFiveStarTenantId == product.Id)
                                    .FirstOrDefaultAsync();

            if (currentCampaign == null)
                return AppResult<bool>.Ok(false);

            if (request.Rate <= 0)
                return AppResult<bool>.Ok(false);

            var maxRunningNumber = 1;

            var fiveStarRatingSubmission = unitOfWork.FiveStarRatingSubmissionRepository.GetQuery();

            if (fiveStarRatingSubmission.Any())
                maxRunningNumber = await fiveStarRatingSubmission
                                           .MaxAsync(x => x.RunningNumber) + 1;
            var modelFiveStarRatingSubmission = new Model.Entities.FiveStarRatingSubmission
            {
                MDFiveStarRatingId = currentCampaign.Id,
                //UserId = request.CurrentUserId,
                Rate = request.Rate,
                ReferenceNumber = $"{product.TenantName.ToUpper()}/RATING/{DateTime.Now.Year}/{maxRunningNumber}",
                RunningNumber = maxRunningNumber,
                Comment = request.Comment,
                ProductName = product.TenantName.ToUpper(),
                //UserEmail = request.UserEmail
            };

            if (request.ProductName.ToLower().Contains("uauc"))
                modelFiveStarRatingSubmission.UserId = request.CurrentUserId;
            else
            {
                if (string.IsNullOrEmpty(request.UserEmail))
                    throw new ArgumentException(Constant.ErrorFromServer + $"The user email is required.");

                modelFiveStarRatingSubmission.UserEmail = request.UserEmail;
                modelFiveStarRatingSubmission.InsertedById = new Guid("05C24761-16F0-496C-973D-97CFD473CF6C");
                modelFiveStarRatingSubmission.UpdatedById = new Guid("05C24761-16F0-496C-973D-97CFD473CF6C");
            }

            unitOfWork.FiveStarRatingSubmissionRepository.Add(modelFiveStarRatingSubmission);

            await unitOfWork.SaveChangesAsync();

            return AppResult<bool>.Ok(true);
        }
    }
}
