using Petronas.Data;
using Petronas.Data.Infrastructure;
using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Helpers
{
    public class NearRepeatHelper
    {
        public static void UpdateNearRepeat(IPetronasUnitOfWork unitOfWork, Guid locationId, Guid? oldLocationId = null)
        {
            return; // TODO: temporary disable NearRepeat
            var context = new PetronasDbContext();
            var query = string.Format(UpdateNearRepeatQuery, locationId.ToString());
            context.Database.ExecuteSqlCommand(query);

            if (oldLocationId.HasValue && oldLocationId.Value != locationId)
            {
                context.Database.ExecuteSqlCommand(string.Format(UpdateNearRepeatQuery,
                    oldLocationId.Value.ToString()));
            }
        }

        public static async Task SaveElement(IPetronasUnitOfWork unitOfWork, Guid uaucReportId)
        {
            await unitOfWork.ExecuteSqlCommandAsync(string.Format(SaveElementQuery, uaucReportId.ToString()));
        }

        private static string SaveElementQuery = @"DELETE dbo.UAUCReportElement
WHERE Id = '{0}'
INSERT INTO dbo.UAUCReportElement
(
    Id,
    UAUCReportId,
    ElementName,
    ElementId,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt,
	RootWord
)
SELECT NEWID(),
       r.Id,
       e.Element,
       e.Id,
       0,
       '00000000-0000-0000-0000-000000000000',
       GETDATE(),
       '00000000-0000-0000-0000-000000000000',
       GETDATE(),
	   e.RootWord
FROM dbo.UAUCReport r
    JOIN dbo.MDElement e
        ON EXISTS
           (
               SELECT value
               FROM STRING_SPLIT(r.Observation, ' ')
               WHERE value = e.OriginalWord COLLATE SQL_Latin1_General_CP1_CI_AS
           )
WHERE r.Id = '{0}'";

        private static string UpdateNearRepeatQuery = @"DECLARE @UpdatedAt DATETIME;
SET @UpdatedAt = GETDATE();

UPDATE s
SET s.IsNearRepeat = 1,
    s.UpdatedAt = @UpdatedAt
FROM dbo.UAUCReport s
    JOIN dbo.UAUCReportChecklist sc
        ON sc.UAUCReportId = s.Id
    JOIN dbo.UAUCReport d
        ON s.LocationId = d.LocationId
           AND s.Id <> d.Id
           AND
           (
               (
                   s.Status IN ( 'Pending Endorsement', 'Pending For Approval' )
                   AND
                   (
                       d.Status IN ( 'Pending Endorsement', 'Pending For Approval' )
                       OR
                       (
                           d.Status IN ( 'Endorsed', 'Approved', 'Closed' )
                           AND ABS(DATEDIFF(DAY, s.ObservationDateTime, d.ObservationDateTime)) <= 14
                       )
                   )
               )
               OR s.Status IN ( 'Endorsed', 'Approved', 'Closed' )
                  AND ABS(DATEDIFF(DAY, s.ObservationDateTime, d.ObservationDateTime)) <= 14
           )
    JOIN dbo.UAUCReportChecklist dc
        ON dc.UAUCReportId = d.Id
           AND sc.ChecklistId = dc.ChecklistId
WHERE s.IsDeleted = 0
      AND sc.IsDeleted = 0
      AND dc.IsDeleted = 0
      AND d.IsDeleted = 0
      AND s.LocationId = '{0}'
      AND
      (
          SELECT COUNT(1)
          FROM
          (
              SELECT e.ElementName
              FROM dbo.UAUCReport es
                  JOIN dbo.UAUCReportElement e
                      ON es.Id = e.UAUCReportId
                  JOIN dbo.UAUCReport ds
                      ON es.Id = s.Id
                         AND ds.Id = d.Id
                  JOIN dbo.UAUCReportElement de
                      ON ds.Id = de.UAUCReportId
              WHERE e.ElementName = de.ElementName
              GROUP BY e.ElementName
          ) AS groupElement
      ) > 1;

UPDATE dbo.UAUCReport
SET IsNearRepeat = 0
WHERE LocationId = '{0}'
      AND UpdatedAt <> @UpdatedAt;";
    }
}
