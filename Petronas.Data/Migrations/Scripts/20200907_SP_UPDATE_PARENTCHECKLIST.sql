IF OBJECT_ID('[dbo].[SP_UPDATE_PARENTCHECKLIST]', 'P') IS NOT NULL
    DROP PROC [dbo].[SP_UPDATE_PARENTCHECKLIST];
GO

CREATE PROCEDURE [dbo].[SP_UPDATE_PARENTCHECKLIST]
AS
BEGIN
    DECLARE @ActionStatus INTEGER = 0;
    SET NOCOUNT ON;
    BEGIN TRY
        UPDATE RC
        SET RC.ParentChecklistId = C.ParentId
        FROM dbo.UAUCReportChecklist RC
            JOIN dbo.MDChecklist C
                ON RC.ChecklistId = C.Id
        WHERE RC.ParentChecklistId IS NULL;

        UPDATE RC
        SET RC.ParentChecklistId = RC.ChecklistId
        FROM dbo.UAUCReportChecklist RC
        WHERE RC.ParentChecklistId IS NULL;
    END TRY
    BEGIN CATCH
        SET @ActionStatus = @@ERROR;
        PRINT 'Error: %1!, %2!.[Failed to update data.]';
    END CATCH;
    SET NOCOUNT OFF;
    RETURN @ActionStatus;
END;