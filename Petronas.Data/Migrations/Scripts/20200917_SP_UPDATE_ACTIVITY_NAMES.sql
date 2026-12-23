IF OBJECT_ID('[dbo].[SP_UPDATE_ACTIVITY_NAMES]', 'P') IS NOT NULL
    DROP PROC [dbo].[SP_UPDATE_ACTIVITY_NAMES];
GO

CREATE PROCEDURE [dbo].[SP_UPDATE_ACTIVITY_NAMES] @StartDate DATE = NULL
AS
BEGIN
    DECLARE @ActionStatus INTEGER = 0;
    SET NOCOUNT ON;
    BEGIN TRY
        MERGE dbo.UAUCReport AS [T]
        USING
        (
            SELECT R.Id AS ReportId,
                   ';' + (
                   (
                       SELECT CONCAT(A.[Name], ';')
                       FROM dbo.UAUCReportActivities RA
                           INNER JOIN dbo.MDActivity A
                               ON RA.ActivityId = A.Id
                                  AND RA.IsDeleted = 0
                                  AND A.IsDeleted = 0
                       WHERE RA.UAUCReportId = R.Id
                       FOR XML PATH, TYPE
                   ).value(N'.[1]', N'nvarchar(max)')
                         ) AS [ActivityNames]
            FROM [dbo].[UAUCReport] R
                INNER JOIN dbo.UAUCReportActivities RA
                    ON R.Id = RA.UAUCReportId
                       AND R.IsDeleted = 0
                       AND RA.IsDeleted = 0
                       --AND [R].[IsWFH] = 0
                INNER JOIN dbo.MDActivity A
                    ON RA.ActivityId = A.Id
                       AND A.IsDeleted = 0
            GROUP BY R.Id
        ) AS [S]
        ON [T].Id = [S].ReportId
        WHEN MATCHED AND (
                             [T].ActivityNames != [S].ActivityNames
                             OR [T].ActivityNames IS NULL
                             OR [S].ActivityNames IS NULL
                         ) THEN
            UPDATE SET [T].ActivityNames = [S].ActivityNames;

    END TRY
    BEGIN CATCH
        SET @ActionStatus = @@ERROR;
        PRINT 'Error: %1!, %2!.[Failed to update data.]';
    END CATCH;
    SET NOCOUNT OFF;
    RETURN @ActionStatus;
END;