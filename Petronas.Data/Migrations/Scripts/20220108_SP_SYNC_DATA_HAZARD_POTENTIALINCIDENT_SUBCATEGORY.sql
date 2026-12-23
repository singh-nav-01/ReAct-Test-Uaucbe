IF OBJECT_ID('[dbo].[SP_SYNC_DATA_HAZARD_POTENTIALINCIDENT_SUBCATEGORY]', 'P') IS NOT NULL
    DROP PROC [dbo].[SP_SYNC_DATA_HAZARD_POTENTIALINCIDENT_SUBCATEGORY];
GO

CREATE PROCEDURE [dbo].[SP_SYNC_DATA_HAZARD_POTENTIALINCIDENT_SUBCATEGORY]
AS
BEGIN
    DECLARE @ActionStatus INTEGER = 0;

    SET NOCOUNT ON;

    BEGIN TRY
        IF EXISTS
        (
            SELECT TOP 1
                   Id
            FROM [summary].[HazardPotentialIncidentSubcategory]
        )
        BEGIN
            TRUNCATE TABLE [summary].[HazardPotentialIncidentSubcategory];
        END;

        INSERT INTO [summary].[HazardPotentialIncidentSubcategory]
        (
            [ObservationDateTime],
            [IsStaff],
            [LocationId],
            [OpuId],
            [BuId],
            [LocationPdtId],
            [OpuPdtId],
            [BuPdtId],
            [ParentChecklistId],
            [ParentChecklistName],
            [HazardClassification],
            [IllnessInjury],
            [FireExplosion],
            [Lopc],
            [LopcCategory],
            [FireCategory],
            [FireCauses],
            [LopcSubcategories],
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
               R.[MDEnterprisePdtId] AS [OpuPdtId],
               R.[BuPdtId],
               RC.ParentChecklistId,
               RTRIM(LTRIM(C.[Name])),
               R.[HazardClassification],
               A.IllnessInjury,
               A.FireExplosion,
               A.Lopc,
               S.LopcCategory,
               S.FireCauses,
               S.FireCategory,
               S.LopcSubcategories,
               COUNT(1) AS ReportCount,
               R.CompanyOid,
			   R.[SponsoringDepartmentId],
               R.SubDepartmentId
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
            LEFT JOIN [dbo].[UAUCAnalyticSubcategory] AS S
                ON R.[Id] = S.[Id]
            JOIN [dbo].MDChecklist C
                ON C.Id = RC.ParentChecklistId
                   AND C.IsDeleted = 0
            JOIN [dbo].UAUCAnalytic A
                ON A.Id = R.Id
                   AND A.IsDeleted = 0
            LEFT JOIN dbo.MDLocation L
                ON R.LocationId = L.Id
                   AND L.IsDeleted = 0
        WHERE (
                  A.IllnessInjury IS NOT NULL
                  OR A.FireExplosion IS NOT NULL
                  OR A.Lopc IS NOT NULL
              )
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
                 R.[MDEnterprisePdtId],
                 R.[BuPdtId],
                 C.[Type],
                 RC.ParentChecklistId,
                 RTRIM(LTRIM(C.[Name])),
                 R.[HazardClassification],
                 A.IllnessInjury,
                 A.FireExplosion,
                 A.Lopc,
                 S.LopcCategory,
                 S.FireCauses,
                 S.FireCategory,
                 S.LopcSubcategories,
                 R.CompanyOid,
				 R.[SponsoringDepartmentId],
                 R.SubDepartmentId;
    END TRY
    BEGIN CATCH
        SET @ActionStatus = @@ERROR;

        PRINT 'Error: %1!, %2!.[Failed to update data.]';
    END CATCH;

    SET NOCOUNT OFF;

    RETURN @ActionStatus;
END;