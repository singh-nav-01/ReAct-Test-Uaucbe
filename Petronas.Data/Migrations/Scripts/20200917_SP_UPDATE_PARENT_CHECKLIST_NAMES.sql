IF OBJECT_ID('[dbo].[SP_UPDATE_PARENT_CHECKLIST_NAMES]', 'P') IS NOT NULL
    DROP PROC [dbo].[SP_UPDATE_PARENT_CHECKLIST_NAMES];
GO

CREATE PROCEDURE [dbo].[SP_UPDATE_PARENT_CHECKLIST_NAMES] @StartDate DATE = NULL
AS
BEGIN
    DECLARE @ActionStatus INTEGER = 0;
    SET NOCOUNT ON;
    BEGIN TRY
        IF OBJECT_ID('tempdb..#tempParentChecklistNames') IS NOT NULL
            DROP TABLE #tempParentChecklistNames;
        CREATE TABLE #tempParentChecklistNames
        (
            ReportId UNIQUEIDENTIFIER NOT NULL,
            ParentChecklistNames NVARCHAR(MAX)
        );

        INSERT INTO #tempParentChecklistNames
        SELECT R.Id AS ReportId,
               ';' + (
               (
                   SELECT CONCAT(RTRIM(LTRIM(C.[Name])), ';')
                   FROM dbo.UAUCReportChecklist RC
                       INNER JOIN dbo.MDChecklist C
                           ON RC.ParentChecklistId = C.Id
                              AND RC.IsDeleted = 0
                              AND C.IsDeleted = 0
                   WHERE RC.UAUCReportId = R.Id
                   GROUP BY C.Name
                   FOR XML PATH, TYPE
               ).value(N'.[1]', N'nvarchar(max)')
                     ) AS [ParentChecklistNames]
        FROM [dbo].[UAUCReport] R
            INNER JOIN dbo.UAUCReportChecklist RC
                ON R.Id = RC.UAUCReportId
                   AND R.IsDeleted = 0
                   AND RC.IsDeleted = 0
                   --AND [R].[IsWFH] = 0
        WHERE RC.ParentChecklistId IS NOT NULL
              AND
              (
                  (
                      @StartDate IS NOT NULL
                      AND R.UpdatedAt >= @StartDate
                  )
                  OR @StartDate IS NULL
              )
        GROUP BY R.Id;

        MERGE [dbo].[UAUCReport] AS [T]
        USING #tempParentChecklistNames AS [S]
        ON ([T].Id = [S].ReportId)
        WHEN MATCHED AND (
                             [T].ParentChecklistNames != [S].ParentChecklistNames
                             OR [T].ParentChecklistNames IS NULL
                             OR [S].ParentChecklistNames IS NULL
                         ) THEN
            UPDATE SET [T].ParentChecklistNames = [S].ParentChecklistNames;

        DROP TABLE #tempParentChecklistNames;

    END TRY
    BEGIN CATCH
        SET @ActionStatus = @@ERROR;
        PRINT 'Error: %1!, %2!.[Failed to update data.]';
    END CATCH;
    SET NOCOUNT OFF;
    RETURN @ActionStatus;
END;