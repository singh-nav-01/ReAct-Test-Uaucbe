DECLARE @AdminId UNIQUEIDENTIFIER;

SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

SELECT *
FROM dbo.UAUCReportChecklist;

INSERT INTO dbo.UAUCReportChecklist
(
    Id,
    UAUCReportId,
    ChecklistId,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt
)
SELECT NEWID(),
       r.UAUCReportId,
       c.Id,
       r.IsDeleted,
       @AdminId,
       GETDATE(),
       @AdminId,
       GETDATE()
FROM IP_Products_HSEOnline_UAUC_Production.dbo.UAUCReportChecklist r
    JOIN IP_Products_HSEOnline_Common_Production.dbo.UAUCChecklist l
        ON r.ChecklistId = l.Id
    JOIN dbo.MDChecklist c
        ON l.Name = c.Name COLLATE Latin1_General_CI_AS
WHERE r.UAUCReportId IN
      (
          SELECT Id FROM dbo.UAUCReport
      );

