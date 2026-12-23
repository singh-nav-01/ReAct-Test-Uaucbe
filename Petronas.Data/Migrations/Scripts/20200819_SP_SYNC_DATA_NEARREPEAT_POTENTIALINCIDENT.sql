IF OBJECT_ID('[dbo].[SP_SYNC_DATA_NEARREPEAT_POTENTIALINCIDENT]', 'P') IS NOT NULL
    DROP PROC [dbo].[SP_SYNC_DATA_NEARREPEAT_POTENTIALINCIDENT];
GO

CREATE PROCEDURE [dbo].[SP_SYNC_DATA_NEARREPEAT_POTENTIALINCIDENT] @StartDate DATETIME
AS
BEGIN
    DECLARE @ActionStatus INTEGER = 0;
    SET NOCOUNT ON;
    BEGIN TRY
        IF @StartDate IS NULL
        BEGIN
            IF EXISTS (SELECT TOP 1 Id FROM [summary].[NearRepeatPotentialIncident])
            BEGIN
                TRUNCATE TABLE [summary].[NearRepeatPotentialIncident];
            END;

            INSERT INTO [summary].[NearRepeatPotentialIncident]
            (
                [LocationId],
                [OpuId],
                [BuId],
                [IllnessInjury],
                [FireExplosion],
                [Lopc],
                [Duplicate],
                [ReportCount]
            )
            SELECT R.LocationId,
                   R.MDEnterpriseId AS OpuId,
                   R.BuId,
                   A.[IllnessInjury],
                   A.[FireExplosion],
                   A.[Lopc],
                   A.Duplicate,
                   COUNT(1) AS ReportCount
            FROM [dbo].[UAUCReport] R
                JOIN [dbo].[UAUCAnalytic] A
                    ON R.Id = A.Id
                       AND R.IsDeleted = 0
                       AND R.ObservationDateTime IS NOT NULL
                       AND R.[Status] IN ( N'Endorsed', N'Closed', N'Approved' )
                       AND A.IsDeleted = 0
                       AND A.Rid > 0
                       AND A.Duplicate IS NOT NULL
                JOIN dbo.MDLocation L
                    ON R.LocationId = L.Id
                       AND L.IsDeleted = 0
                       AND
                       (
                           L.IsHideForUAUC IS NULL
                           OR L.IsHideForUAUC = 0
                       )
            GROUP BY R.LocationId,
                     R.MDEnterpriseId,
                     R.BuId,
                     A.[IllnessInjury],
                     A.[FireExplosion],
                     A.[Lopc],
                     A.Duplicate;
        END;
        ELSE
            RETURN 1;

    END TRY
    BEGIN CATCH
        SET @ActionStatus = @@ERROR;
        PRINT 'Error: %1!, %2!.[Failed to update data.]';
    END CATCH;
    SET NOCOUNT OFF;
    RETURN @ActionStatus;
END;