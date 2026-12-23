DECLARE @AdminId UNIQUEIDENTIFIER;

SELECT @AdminId = Id
FROM dbo.AspNetUsers
WHERE UserName LIKE '%SystemAdmin%';

--SELECT *
--FROM dbo.UAUCReportChecklist;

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
FROM IP_Products_UAUC_Main_PETCO.dbo.UAUCReportChecklist r
    JOIN IP_Products_UAUC_Common_PETCO.dbo.UAUCChecklist l
        ON r.ChecklistId = l.Id
    JOIN dbo.MDChecklist c
        ON l.Name = c.Name COLLATE Latin1_General_CI_AS
WHERE r.UAUCReportId NOT IN
      (
          SELECT UAUCReportId FROM dbo.UAUCReportChecklist
      )
	  AND r.UAUCReportId IN (
		SELECT Id FROM dbo.UAUCReport
	  )

