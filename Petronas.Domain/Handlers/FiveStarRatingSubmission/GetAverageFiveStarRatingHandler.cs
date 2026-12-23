using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.FiveStarRatingSubmission
{
    public class GetAverageFiveStarRatingHandler : BaseHandler, ICommandHandler<AverageFiveStarRatingViewModelCommand, AverageFiveStarRatingViewModel>
    {
        public GetAverageFiveStarRatingHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        public async Task<AverageFiveStarRatingViewModel> ExecuteAsync(AverageFiveStarRatingViewModelCommand request)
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

            var result = new AverageFiveStarRatingViewModel();

            result.TotalFeedback = query.Count();

            var fiveStar = await query
                            .GroupBy(x => x.Rate)
                            .Select(x => new
                            {
                                x.Key,
                                Data = x.Select(n => new
                                {
                                    n.Rate,
                                    n.UserId
                                })
                            }).ToListAsync();

            result.Items = fiveStar.Select(x =>
            {
                var nameNColor = GetNameAndColor(x.Key);
                var countRate = x.Data.Count();

                var value = result.TotalFeedback != 0 ? Math.Round((decimal)countRate / result.TotalFeedback * 100, 0) : 0;

                var model = new StarRatingSubmissionViewModel
                {
                    Color = nameNColor.Color,
                    Name = nameNColor.Name,
                    Value = countRate,
                    PercentVaue = value,
                    TotalValue = countRate * x.Key
                };

                return model;
            });

            return result;
        }

        private (string Name, string Color) GetNameAndColor(int Rate)
        {
            string Name = string.Empty;
            var Color = string.Empty;

            if (Rate == (int)EnumFiveRate.One)
            {
                Name = Rate.ToString();
                Color = "#00A19C";
            }
            if (Rate == (int)EnumFiveRate.Two)
            {
                Name = Rate.ToString();
                Color = "#00908C";
            }
            if (Rate == (int)EnumFiveRate.Three)
            {
                Name = Rate.ToString();
                Color = "#007874";
            }
            if (Rate == (int)EnumFiveRate.Four)
            {
                Name = Rate.ToString();
                Color = "#006360";
            }
            if (Rate == (int)EnumFiveRate.Five)
            {
                Name = Rate.ToString();
                Color = "#004846";
            }

            return (Name, Color);
        }

    }
    public enum EnumFiveRate
    {
        One = 1,
        Two,
        Three,
        Four,
        Five
    }
}
