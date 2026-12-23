IF OBJECT_ID('[dbo].[SP_SYNC_DATA_NEARREPEAT_DETAILS]', 'P') IS NOT NULL
    DROP PROC [dbo].[SP_SYNC_DATA_NEARREPEAT_DETAILS];
GO

CREATE PROCEDURE [dbo].[SP_SYNC_DATA_NEARREPEAT_DETAILS] @StartDate DATETIME
AS
BEGIN
    DECLARE @ActionStatus INTEGER = 0;

    SET NOCOUNT ON;

    BEGIN TRY
        IF @StartDate IS NULL
        BEGIN
            IF EXISTS (SELECT TOP 1 Id FROM [summary].[NearRepeatDetails])
            BEGIN
                TRUNCATE TABLE [summary].[NearRepeatDetails];
            END;

            INSERT INTO [summary].[NearRepeatDetails]
            (
                LocationId,
                OpuId,
                BuId,
                [LocationPdtId],
                [OpuPdtId],
                [BuPdtId],
                IsStaff,
                IsUnsafeAct,
                IsUnsafeCondition,
                IsSafeAct,
                IllnessInjury,
                FireExplosion,
                Lopc,
                Observation,
                Duplicate,
                ParentChecklistIds,
                ParentChecklistNames,
                ReportCount,
                CompanyOid,
				[SponsoringDepartmentId],
                SubDepartmentId,
                AiscObservationSource
            )
            SELECT T.LocationId,
                   T.MDEnterpriseId AS OpuId,
                   T.BuId,
                   T.[LocationPdtId],
                   T.[OpuPdtId],
                   T.[BuPdtId],
                   T.IsStaff,
                   T.IsUnsafeAct,
                   T.IsUnsafeCondition,
                   T.IsSafeAct,
                   A.IllnessInjury,
                   A.FireExplosion,
                   A.Lopc,
                   T.Observation,
                   A.Duplicate,
                   T.ParentChecklistIds,
                   T.ParentChecklistNames,
                   COUNT(1) AS ReportCount,
                   T.CompanyOid,
				   T.[SponsoringDepartmentId],
                   T.SubDepartmentId,
                   T.AiscObservationSource
            FROM
            (
                SELECT R.Id,
                       R.LocationId,
                       R.MDEnterpriseId,
                       R.BuId,
                       R.[LocationPdtId],
                       R.[MDEnterprisePdtId] AS OpuPdtId,
                       R.[BuPdtId],
                       R.IsStaff,
                       R.IsUnsafeAct,
                       R.IsUnsafeCondition,
                       R.IsSafeAct,
                       R.Observation,
                       ';' + (
                       (
                           SELECT CONCAT(RTRIM(LTRIM(C.[Id])), ';')
                           FROM dbo.UAUCReportChecklist RC
                               JOIN dbo.MDChecklist C
                                   ON RC.ParentChecklistId = C.Id
                                      AND RC.IsDeleted = 0
                                      AND C.IsDeleted = 0
                           WHERE RC.UAUCReportId = R.Id
                           GROUP BY C.[Id]
                           FOR XML PATH, TYPE
                       ).value(N'.[1]', N'nvarchar(max)')
                             ) AS [ParentChecklistIds],
                       ';' + (
                       (
                           SELECT CONCAT(RTRIM(LTRIM(C.[Name])), ';')
                           FROM dbo.UAUCReportChecklist RC
                               JOIN dbo.MDChecklist C
                                   ON RC.ParentChecklistId = C.Id
                                      AND RC.IsDeleted = 0
                                      AND C.IsDeleted = 0
                           WHERE RC.UAUCReportId = R.Id
                           GROUP BY C.Name
                           FOR XML PATH, TYPE
                       ).value(N'.[1]', N'nvarchar(max)')
                             ) AS [ParentChecklistNames],
                       R.CompanyOid,
					   R.[SponsoringDepartmentId],
                       R.SubDepartmentId,
                       R.AiscObservationSource
                FROM [dbo].[UAUCReport] AS R
                    LEFT JOIN dbo.UAUCReportChecklist RC
                        ON R.Id = RC.UAUCReportId
                           AND RC.IsDeleted = 0
                           AND [R].[IsWFH] = 0
                WHERE R.ObservationDateTime IS NOT NULL
                      AND R.[Status] IN ( N'Endorsed', N'Closed', N'Approved' )
                      AND R.IsDeleted = 0
                GROUP BY R.Id,
                         R.LocationId,
                         R.MDEnterpriseId,
                         R.BuId,
                         R.[LocationPdtId],
                         R.[MDEnterprisePdtId],
                         R.[BuPdtId],
                         R.IsStaff,
                         R.IsUnsafeAct,
                         R.IsUnsafeCondition,
                         R.IsSafeAct,
                         R.Observation,
                         R.CompanyOid,
						 R.[SponsoringDepartmentId],
                         R.SubDepartmentId,
                         R.AiscObservationSource
            ) AS T
                JOIN [dbo].[UAUCAnalytic] A
                    ON T.Id = A.Id
                       AND A.IsDeleted = 0
                LEFT JOIN dbo.MDLocation L
                    ON T.LocationId = L.Id
                       AND L.IsDeleted = 0
            WHERE A.Rid > 0
                  AND
                  (
                      L.IsHideForUAUC IS NULL
                      OR L.IsHideForUAUC = 0
                  )
            GROUP BY T.LocationId,
                     T.MDEnterpriseId,
                     T.BuId,
                     T.[LocationPdtId],
                     T.[OpuPdtId],
                     T.[BuPdtId],
                     T.IsStaff,
                     T.IsUnsafeAct,
                     T.IsUnsafeCondition,
                     T.IsSafeAct,
                     A.IllnessInjury,
                     A.FireExplosion,
                     A.Lopc,
                     T.Observation,
                     A.Duplicate,
                     T.ParentChecklistIds,
                     T.ParentChecklistNames,
                     T.CompanyOid,
					 T.[SponsoringDepartmentId],
                     T.SubDepartmentId,
                     T.AiscObservationSource;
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