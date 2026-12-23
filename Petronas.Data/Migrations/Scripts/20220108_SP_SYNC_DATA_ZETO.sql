IF OBJECT_ID('[dbo].[SP_SYNC_DATA_ZETO]', 'P') IS NOT NULL
    DROP PROC [dbo].[SP_SYNC_DATA_ZETO];
GO

CREATE PROCEDURE [dbo].[SP_SYNC_DATA_ZETO] @StartDate DATETIME
AS
BEGIN
    DECLARE @ActionStatus INTEGER = 0;
    SET NOCOUNT ON;
    BEGIN TRY
        IF @StartDate IS NULL
        BEGIN
            IF EXISTS (SELECT TOP 1 Id FROM [summary].[Zeto])
            BEGIN
                TRUNCATE TABLE [summary].[Zeto];
            END;

            INSERT INTO [summary].[Zeto]
            (
                [ObservationDateTime],
                [IsStaff],
                [LocationId],
                [OpuId],
                [BuId],
                [LocationPdtId],
                [OpuPdtId],
                [BuPdtId],
                [ZetoId],
                [ReportCount],
                [CompanyOid],
				[SponsoringDepartmentId],
                [SubDepartmentId]
            )
            SELECT CAST(R.ObservationDateTime AS DATE) AS ObservationDate,
                   R.IsStaff,
                   R.LocationId,
                   R.MDEnterpriseId AS OpuId,
                   R.BuId,
                   R.[LocationPdtId],
                   R.MDEnterprisePdtId AS [OpuPdtId],
                   R.[BuPdtId],
                   A.PotentialZetoId,
                   COUNT(1) AS ReportCount,
                   R.CompanyOid,
				   R.[SponsoringDepartmentId],
                   R.SubDepartmentId
            FROM [dbo].[UAUCReport] R
                JOIN [dbo].UAUCAnalytic A
                    ON A.Id = R.Id
                       AND A.IsDeleted = 0
                       AND R.IsDeleted = 0
                       AND R.ObservationDateTime IS NOT NULL
                       AND R.[Status] IN ( N'Endorsed', N'Closed', N'Approved' )
                       AND R.[IsWFH] = 0
                JOIN dbo.UAUCAnalyticZeto Z
                    ON A.PotentialZetoId = Z.Id
                       AND Z.IsDeleted = 0
                       AND Z.ZetoDescription != 'Non A Zeto'
                JOIN dbo.MDLocation L
                    ON R.LocationId = L.Id
                       AND L.IsDeleted = 0
                       AND
                       (
                           L.IsHideForUAUC IS NULL
                           OR L.IsHideForUAUC = 0
                       )
            GROUP BY CAST(R.ObservationDateTime AS DATE),
                     R.IsStaff,
                     R.LocationId,
                     R.MDEnterpriseId,
                     R.BuId,
                     R.[LocationPdtId],
                     R.MDEnterprisePdtId,
                     R.[BuPdtId],
                     A.PotentialZetoId,
                     R.CompanyOid,
					 R.[SponsoringDepartmentId],
                     R.SubDepartmentId;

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