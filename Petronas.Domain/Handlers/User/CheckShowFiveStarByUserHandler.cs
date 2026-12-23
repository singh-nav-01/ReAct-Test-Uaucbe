
using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.User;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.User
{
    public class CheckShowFiveStarByUserHandler : BaseHandler, ICommandHandler<CheckShowFiveStarByUserCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;

        public CheckShowFiveStarByUserHandler(IPetronasUnitOfWork unitOfWork,
            IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<bool> ExecuteAsync(CheckShowFiveStarByUserCommand request)
        {
            var productName = request.ProductName.ToLower();
            var isSubmitted = false;
            var currentDate = DateTime.Now.Date;
            var lstCurrentFeedbackIds = await unitOfWork.MDFiveStarRatingRepository
                                            .GetQuery(t => t.MDFiveStarTenant.TenantName.ToLower() == productName && t.StartDate <= currentDate && t.EndDate >= currentDate).Select(t => t.Id).ToListAsync();

            if (!lstCurrentFeedbackIds.Any())
            {
                return false;
            }

            if (productName.Contains("uauc"))
            {
                var userId = _signInManager.CurrentUserId;

                isSubmitted = await unitOfWork.FiveStarRatingSubmissionRepository
                                           .GetQuery()
                                           .AnyAsync(x => lstCurrentFeedbackIds.Contains(x.MDFiveStarRatingId.Value)
                                                       && x.UserId == userId);

            }
            else
            {
                if (string.IsNullOrEmpty(request.UserEmail))
                    throw new Exception("The UserEmail is required.");

                isSubmitted = await unitOfWork.FiveStarRatingSubmissionRepository
                                           .GetQuery()
                                           .AnyAsync(x => lstCurrentFeedbackIds.Contains(x.MDFiveStarRatingId.Value)
                                                       && x.UserEmail == request.UserEmail);
            }

            var isShowFiveStarFeedback = !isSubmitted;


            return isShowFiveStarFeedback;
        }
    }
}
