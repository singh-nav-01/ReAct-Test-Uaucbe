IF OBJECT_ID('[dbo].[SP_SYNC_DATA_NEARREPEAT_PARENTCHECKLIST_DETAILS]', 'P') IS NOT NULL
    DROP PROC [dbo].[SP_SYNC_DATA_NEARREPEAT_PARENTCHECKLIST_DETAILS];
GO

CREATE PROCEDURE [dbo].[SP_SYNC_DATA_NEARREPEAT_PARENTCHECKLIST_DETAILS] @StartDate DATETIME
AS
BEGIN
    DECLARE @ActionStatus INTEGER = 0;
    SET NOCOUNT ON;
    BEGIN TRY
        IF @StartDate IS NULL
        BEGIN
            IF EXISTS
            (
                SELECT TOP 1
                       Id
                FROM [summary].[NearRepeatParentChecklistDetails]
            )
            BEGIN
                TRUNCATE TABLE [summary].[NearRepeatParentChecklistDetails];
            END;

            INSERT INTO [summary].[NearRepeatParentChecklistDetails]
            (
                LocationId,
                OpuId,
                BuId,
                [LocationPdtId],
                [OpuPdtId],
                [BuPdtId],
                IsStaff,
                ParentChecklistId,
                IsUnsafeAct,
                IsUnsafeCondition,
                IsSafeAct,
                IllnessInjury,
                FireExplosion,
                Lopc,
                Observation,
                Duplicate,
                ReportCount,
                CompanyOid,
				[SponsoringDepartmentId],
                SubDepartmentId,
                AiscObservationSource
            )
            SELECT R.LocationId,
                   R.MDEnterpriseId AS OpuId,
                   R.BuId,
                   R.[LocationPdtId],
                   R.[MDEnterprisePdtId] AS OpuPdtId,
                   R.[BuPdtId],
                   R.IsStaff,
                   RC.ParentChecklistId,
                   R.IsUnsafeAct,
                   R.IsUnsafeCondition,
                   R.IsSafeAct,
                   A.IllnessInjury,
                   A.FireExplosion,
                   A.Lopc,
                   R.Observation,
                   A.Duplicate,
                   COUNT(1) AS ReportCount,
                   R.CompanyOid,
				   R.[SponsoringDepartmentId],
                   R.SubDepartmentId,
                   R.AiscObservationSource
            FROM
            (
                SELECT ParentChecklistId,
                       UAUCReportId
                FROM [dbo].[UAUCReportChecklist]
                WHERE IsDeleted = 0
                GROUP BY ParentChecklistId,
                         UAUCReportId
            ) AS RC
                JOIN [dbo].[UAUCReport] R
                    ON RC.UAUCReportId = R.Id
                       AND R.IsDeleted = 0
                       AND R.ObservationDateTime IS NOT NULL
                       AND R.[Status] IN ( N'Endorsed', N'Closed', N'Approved' )
                       AND [R].[IsWFH] = 0
                JOIN [dbo].[UAUCAnalytic] A
                    ON R.Id = A.Id
                       AND A.IsDeleted = 0
                LEFT JOIN dbo.MDLocation L
                    ON R.LocationId = L.Id
                       AND L.IsDeleted = 0
            WHERE A.Rid > 0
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
                     RC.ParentChecklistId,
                     R.IsUnsafeAct,
                     R.IsUnsafeCondition,
                     R.IsSafeAct,
                     A.IllnessInjury,
                     A.FireExplosion,
                     A.Lopc,
                     R.Observation,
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