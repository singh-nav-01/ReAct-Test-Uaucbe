IF OBJECT_ID('[dbo].[SP_SYNC_DATA_NEARREPEAT]', 'P') IS NOT NULL
    DROP PROC [dbo].[SP_SYNC_DATA_NEARREPEAT];
GO

CREATE PROCEDURE [dbo].[SP_SYNC_DATA_NEARREPEAT] @StartDate DATETIME
AS
BEGIN
    DECLARE @ActionStatus INTEGER = 0;
    SET NOCOUNT ON;
    BEGIN TRY
        IF @StartDate IS NULL
        BEGIN
            IF EXISTS (SELECT TOP 1 Id FROM [summary].[NearRepeat])
            BEGIN
                TRUNCATE TABLE [summary].[NearRepeat];
            END;

            INSERT INTO [summary].[NearRepeat]
            (
                [LocationId],
                [OpuId],
                [BuId],
                [LocationPdtId],
                [OpuPdtId],
                [BuPdtId],
                [IsStaff],
                [IsUnsafeAct],
                [IsUnsafeCondition],
                [IsSafeAct],
                [Duplicate],
                [ReportCount],
                [CompanyOid],
				[SponsoringDepartmentId],
                [SubDepartmentId],
                [AiscObservationSource]
            )
            SELECT R.LocationId,
                   R.MDEnterpriseId AS OpuId,
                   R.BuId,
                   R.[LocationPdtId],
                   R.[MDEnterprisePdtId] AS OpuPdtId,
                   R.[BuPdtId],
                   R.IsStaff,
                   R.[IsUnsafeAct],
                   R.[IsUnsafeCondition],
                   R.[IsSafeAct],
                   A.Duplicate,
                   COUNT(1) AS ReportCount,
                   R.CompanyOid,
				   R.[SponsoringDepartmentId],
                   R.SubDepartmentId,
                   R.AiscObservationSource
            FROM [dbo].[UAUCReport] R
                JOIN [dbo].[UAUCAnalytic] A
                    ON R.Id = A.Id
                       AND R.IsDeleted = 0
                       AND R.ObservationDateTime IS NOT NULL
                       AND R.[Status] IN ( N'Endorsed', N'Closed', N'Approved' )
                       AND A.IsDeleted = 0
                       AND A.Rid > 0
                       AND [R].[IsWFH] = 0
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
                     R.[LocationPdtId],
                     R.[MDEnterprisePdtId],
                     R.[BuPdtId],
                     R.IsStaff,
                     R.[IsUnsafeAct],
                     R.[IsUnsafeCondition],
                     R.[IsSafeAct],
                     A.Duplicate,
                     R.CompanyOid,
					 R.[SponsoringDepartmentId],
                     R.SubDepartmentId,
                     R.AiscObservationSource;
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