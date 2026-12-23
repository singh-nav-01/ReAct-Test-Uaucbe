using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.ExternalService;
using Petronas.Domain.ViewModel.ExternalService;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.ExternalService
{
    public class
        AbrPotentialZetoViolationHandler : ICommandHandler<AbrPotentialZetoViolationCommand,
            List<AbrPotentialZetoViolationGroupItemModel>>
    {
        #region Properties


        private readonly IPetronasUnitOfWork _unitOfWork;

        #endregion

        #region Constructor

        public AbrPotentialZetoViolationHandler(IPetronasUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        #endregion

        #region Methods

        public async Task<List<AbrPotentialZetoViolationGroupItemModel>> ExecuteAsync(
            AbrPotentialZetoViolationCommand request)
        {
            

            var dataBu = _unitOfWork.SqlQuery<AbrPotentialZetoViolationRawDataModel>(
                @"SELECT RawData.Bu,
       RawData.IsZeto,
       RawData.IsSafeAct,
       RawData.IsUnsafeAct,
       RawData.IsUnsafeCondition,
       COUNT(1) [Count],
       RawData.StopWork,
       MAX(RawData.UpdatedAt) AS LastUpdatedAt
FROM
(
    SELECT ISNULL(r.StopWork, 0) StopWork,
           r.IsSafeAct,
           r.IsUnsafeAct,
           r.IsUnsafeCondition,
           e.Name Bu,
           CASE
               WHEN a.PotentialZetoId IS NULL
                    OR a.PotentialZetoId = '82B14B9F-8E08-4709-9AE4-608C9006C2CC' THEN
                   CAST(0 AS BIT)
               ELSE
                   CAST(1 AS BIT)
           END AS IsZeto,
           r.UpdatedAt
    FROM dbo.UAUCReport r WITH (NOLOCK)
        LEFT JOIN dbo.UAUCAnalytic a WITH (NOLOCK)
            ON r.Id = a.Id
        JOIN dbo.MDEnterprise e WITH (NOLOCK)
            ON r.BuId = e.Id
        LEFT JOIN dbo.MDLocation l WITH (NOLOCK)
            ON r.LocationId = l.Id
               AND l.IsDeleted = 0
    WHERE r.IsDeleted = 0
          AND r.ObservationDateTime IS NOT NULL
          AND r.Status IN ( 'Endorsed', 'Approved', 'Closed' )
          AND r.IsNearMiss = 0
          AND r.IsWFH = 0
          AND
          (
              l.IsHideForUAUC IS NULL
              OR l.IsHideForUAUC = 0
          )
) AS RawData
GROUP BY RawData.StopWork,
         RawData.IsSafeAct,
         RawData.IsUnsafeAct,
         RawData.IsUnsafeCondition,
         RawData.IsZeto,
         RawData.Bu
ORDER BY RawData.Bu;");


            var dataBuPdt = _unitOfWork.SqlQuery<AbrPotentialZetoViolationRawDataModel>(
                @"SELECT RawData.Bu,
       RawData.IsZeto,
       RawData.IsSafeAct,
       RawData.IsUnsafeAct,
       RawData.IsUnsafeCondition,
       COUNT(1) [Count],
       RawData.StopWork,
       MAX(RawData.UpdatedAt) AS LastUpdatedAt
FROM
(
    SELECT ISNULL(r.StopWork, 0) StopWork,
           r.IsSafeAct,
           r.IsUnsafeAct,
           r.IsUnsafeCondition,
           e.Name Bu,
           CASE
               WHEN a.PotentialZetoId IS NULL
                    OR a.PotentialZetoId = '82B14B9F-8E08-4709-9AE4-608C9006C2CC' THEN
                   CAST(0 AS BIT)
               ELSE
                   CAST(1 AS BIT)
           END AS IsZeto,
           r.UpdatedAt
    FROM dbo.UAUCReport r WITH (NOLOCK)
        LEFT JOIN dbo.UAUCAnalytic a WITH (NOLOCK)
            ON r.Id = a.Id
        JOIN dbo.MDEnterprise e WITH (NOLOCK)
            ON r.BuPdtId = e.Id
        LEFT JOIN dbo.MDLocation l WITH (NOLOCK)
            ON r.LocationId = l.Id
               AND l.IsDeleted = 0
    WHERE r.IsDeleted = 0
          AND r.ObservationDateTime IS NOT NULL
          AND r.Status IN ( 'Endorsed', 'Approved', 'Closed' )
          AND r.IsNearMiss = 0
          AND r.IsWFH = 0
          AND
          (
              l.IsHideForUAUC IS NULL
              OR l.IsHideForUAUC = 0
          )
          AND r.BuPdtId <> r.BuId
) AS RawData
GROUP BY RawData.StopWork,
         RawData.IsSafeAct,
         RawData.IsUnsafeAct,
         RawData.IsUnsafeCondition,
         RawData.IsZeto,
         RawData.Bu
ORDER BY RawData.Bu;");

            foreach (var data in dataBu)
            {
                var itemBuPdt = dataBuPdt.FirstOrDefault(t =>
                    t.IsZeto == data.IsZeto && t.Bu == data.Bu && data.IsSafeAct == t.IsSafeAct && data.IsUnsafeAct == t.IsUnsafeAct && data.IsUnsafeCondition == t.IsUnsafeCondition
                     && t.StopWork == data.StopWork);
                if (itemBuPdt != null)
                {
                    data.Count += itemBuPdt.Count;
                }
            }

            var result = new List<AbrPotentialZetoViolationGroupItemModel>();
            var groupSafeActBu = dataBu.Where(t => t.IsSafeAct).GroupBy(t => new { t.IsSafeAct, t.IsZeto, t.Bu, t.StopWork }).Select(t => new AbrPotentialZetoViolationGroupItemModel
            {
                Bu = t.Key.Bu,
                IsZeto = t.Key.IsZeto,
                StopWork = t.Key.StopWork,
                HazardClassification = "Safe Act",
                Count = t.Select(c => c.Count).Sum()
            }).ToList();

            var groupUnsafeActBu = dataBu.Where(t => t.IsUnsafeAct).GroupBy(t => new { t.IsUnsafeAct, t.IsZeto, t.Bu, t.StopWork }).Select(t => new AbrPotentialZetoViolationGroupItemModel
            {
                Bu = t.Key.Bu,
                IsZeto = t.Key.IsZeto,
                StopWork = t.Key.StopWork,
                HazardClassification = "Unsafe Act",
                Count = t.Select(c => c.Count).Sum()
            }).ToList();

            var groupUnsafeConditionBu = dataBu.Where(t => t.IsUnsafeCondition).GroupBy(t => new { t.IsUnsafeCondition, t.IsZeto, t.Bu, t.StopWork }).Select(t => new AbrPotentialZetoViolationGroupItemModel
            {
                Bu = t.Key.Bu,
                IsZeto = t.Key.IsZeto,
                StopWork = t.Key.StopWork,
                HazardClassification = "Unsafe Condition",
                Count = t.Select(c => c.Count).Sum()
            }).ToList();

            result.AddRange(groupSafeActBu);
            result.AddRange(groupUnsafeConditionBu);
            result.AddRange(groupUnsafeActBu);
            result = result.OrderBy(t => t.Bu).ThenBy(t => t.HazardClassification).ToList();
            return result;
        }

        #endregion
    }
}
