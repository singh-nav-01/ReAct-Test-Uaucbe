using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel;
using System;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.FiveStarRatingSubmission
{
    public class SearchAverageFiveStarRatingHandler : BaseHandler, ICommandHandler<SearchAverageFiveStarRatingViewModelCommand, PaginatedResult<FiveStarRatingSubmissionViewModel>>
    {
        public SearchAverageFiveStarRatingHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        public async Task<PaginatedResult<FiveStarRatingSubmissionViewModel>> ExecuteAsync(SearchAverageFiveStarRatingViewModelCommand request)
        {
            var query = unitOfWork.FiveStarRatingSubmissionRepository
                            .GetQuery();

            if (!string.IsNullOrEmpty(request.ReferenceNumber) || !string.IsNullOrWhiteSpace(request.ReferenceNumber))
                query = query.Where(x => x.ReferenceNumber == request.ReferenceNumber);

            if (request.SurveyId.HasValue)
                query = query.Where(x => x.MDFiveStarRatingId == request.SurveyId);

            if (request.StartDate.HasValue)
                query = query.Where(x => EntityFunctions.TruncateTime(x.InsertedAt) >= request.StartDate);

            if (request.EndDate.HasValue)
            {
                var toDate = request.EndDate.Value.AddDays(1);
                query = query.Where(x => EntityFunctions.TruncateTime(x.InsertedAt) <= request.EndDate);
            }

            if (!string.IsNullOrEmpty(request.TenantId))
            {
                Guid tenantId = Guid.Empty;
                var lstTenantId = request.TenantId.Split(',')
                                        .Where(x => Guid.TryParse(x, out tenantId))
                                        .Select(x => tenantId)
                                        .Where(x => x != Guid.Empty)
                                        .ToList();

                query = query.Where(x => x.MDFiveStarRating.MDFiveStarTenantId.HasValue && lstTenantId.Contains(x.MDFiveStarRating.MDFiveStarTenantId.Value));
            }

            if (request.Rate.HasValue && request.Rate > 0)
                query = query.Where(x => x.Rate == request.Rate);

            var totalCount = await query.CountAsync();

            var data = query.Select(x => new FiveStarRatingSubmissionViewModel
            {
                Id = x.Id,
                ReferenceNumber = x.ReferenceNumber,
                Rate = x.Rate,
                Comment = x.Comment,
                InsertedAt = x.InsertedAt,
                SubmitterId = x.UserId,
                Submitter = x.User.DisplayName,
                ProductName = x.ProductName,
                UserEmail = x.UserEmail
            });

            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
                data = data.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                data = data.OrderBy(o => o.ReferenceNumber);

            var results = request.IsExport ? await data.ToListAsync() : await data.Skip(request.PageNumber * request.PageSize)
                                     .Take(request.PageSize)
                                     .ToListAsync();

            results = results.Select(x => new FiveStarRatingSubmissionViewModel
            {
                Id = x.Id,
                ReferenceNumber = x.ReferenceNumber,
                Rate = x.Rate,
                Comment = x.Comment,
                InsertedAt = x.InsertedAt,
                Submitter = x.SubmitterId.HasValue ? x.Submitter : x.UserEmail,
                ProductName = x.ProductName,
                UserEmail = x.UserEmail
            }).ToList();

            return new PaginatedResult<FiveStarRatingSubmissionViewModel>(
                    request.PageNumber,
                    request.PageSize,
                    totalCount,
                    results);
        }
    }
}
