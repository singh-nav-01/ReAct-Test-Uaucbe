IF OBJECT_ID('[dbo].[SP_SYNC_DATA_POTENTIAL_INCIDENT_CATEGORY]', 'P') IS NOT NULL
    DROP PROC [dbo].[SP_SYNC_DATA_POTENTIAL_INCIDENT_CATEGORY];
GO

CREATE PROCEDURE [dbo].[SP_SYNC_DATA_POTENTIAL_INCIDENT_CATEGORY]
AS
BEGIN
    DECLARE @ActionStatus INTEGER = 0;
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (SELECT TOP 1 [Type] FROM [summary].[PotentialIncidentCategory])
        BEGIN
            TRUNCATE TABLE [summary].[PotentialIncidentCategory];
        END;

        IF OBJECT_ID('tempdb..#tempPICategory') IS NOT NULL
            DROP TABLE #tempPICategory;
        CREATE TABLE #tempPICategory
        (
            Category NVARCHAR(MAX)
        );

        IF OBJECT_ID('tempdb..#tempPotentialIncident') IS NOT NULL
            DROP TABLE #tempPotentialIncident;

        CREATE TABLE #tempPotentialIncident
        (
            ObservationDate DATETIME NOT NULL,
            IsStaff BIT NOT NULL,
            LocationId UNIQUEIDENTIFIER,
            OpuId UNIQUEIDENTIFIER NOT NULL,
            BuId UNIQUEIDENTIFIER,
            LocationPdtId UNIQUEIDENTIFIER,
            OpuPdtId UNIQUEIDENTIFIER,
            BuPdtId UNIQUEIDENTIFIER,
            People NVARCHAR(MAX),
            Entity NVARCHAR(MAX),
            Issue NVARCHAR(MAX),
            SpecLocation NVARCHAR(MAX),
            Activity NVARCHAR(MAX),
            IllnessInjury BIT,
            FireExplosion BIT,
            Lopc BIT,
            CompanyOid NVARCHAR(4),
            [SponsoringDepartmentId] UNIQUEIDENTIFIER,
            SubDepartmentId UNIQUEIDENTIFIER
        );

        INSERT INTO #tempPotentialIncident
        (
            ObservationDate,
            IsStaff,
            LocationId,
            OpuId,
            BuId,
            [LocationPdtId],
            [OpuPdtId],
            [BuPdtId],
            People,
            Entity,
            Issue,
            SpecLocation,
            Activity,
            IllnessInjury,
            FireExplosion,
            Lopc,
            CompanyOid,
			[SponsoringDepartmentId],
            SubDepartmentId
        )
        SELECT CAST(R.ObservationDateTime AS DATE) AS ObservationDate,
               R.IsStaff,
               R.LocationId,
               R.MDEnterpriseId AS OpuId,
               R.BuId,
               R.[LocationPdtId],
               R.MDEnterprisePdtId AS [OpuPdtId],
               R.[BuPdtId],
               AP.People,
               AP.Entity,
               AP.Issue,
               AP.SpecLocation,
               AP.Activity,
               A.IllnessInjury,
               A.FireExplosion,
               A.Lopc,
               R.CompanyOid,
			   R.[SponsoringDepartmentId],
               R.SubDepartmentId
        FROM dbo.UAUCAnalyticPreprocessing AP
            JOIN [dbo].[UAUCReport] R
                ON AP.Id = R.Id
                   AND AP.IsDeleted = 0
                   AND R.IsDeleted = 0
                   AND R.ObservationDateTime IS NOT NULL
                   AND R.[Status] IN ( N'Endorsed', N'Closed', N'Approved' )
                   AND [R].[IsWFH] = 0
            JOIN dbo.UAUCAnalytic A
                ON R.Id = A.Id
                   AND A.IsDeleted = 0
            LEFT JOIN dbo.MDLocation L
                ON R.LocationId = L.Id
                   AND L.IsDeleted = 0
        WHERE (
                  L.IsHideForUAUC IS NULL
                  OR L.IsHideForUAUC = 0
              );

        -- ******People CATEGORY******
        IF NOT EXISTS
        (
            SELECT TOP 1
                   [Type]
            FROM [summary].[PotentialIncidentCategory]
            WHERE [Type] = 'People'
        )
        BEGIN
            INSERT INTO #tempPICategory
            (
                Category
            )
            SELECT Category
            FROM
            (
                SELECT DISTINCT
                       (value) AS Category
                FROM dbo.UAUCAnalyticPreprocessing AP
                    CROSS APPLY STRING_SPLIT(AP.People, ';')
                WHERE AP.IsDeleted = 0
                      AND AP.People IS NOT NULL
                      AND AP.People != ''
            ) AS Extend1
            WHERE Extend1.Category != '';

            INSERT INTO [summary].[PotentialIncidentCategory]
            (
                [Type],
                [Name],
                [LocationId],
                [OpuId],
                [BuId],
                [LocationPdtId],
                [OpuPdtId],
                [BuPdtId],
                [ObservationDateTime],
                [IsStaff],
                [IllnessInjury],
                [FireExplosion],
                [Lopc],
                [ReportCount],
                [CompanyOid],
				[SponsoringDepartmentId],
                [SubDepartmentId]
            )
            SELECT 'People' AS [Type],
                   tI.Category,
                   Extend1.LocationId,
                   Extend1.OpuId,
                   Extend1.BuId,
                   Extend1.LocationPdtId,
                   Extend1.OpuPdtId,
                   Extend1.BuPdtId,
                   Extend1.ObservationDate,
                   Extend1.IsStaff,
                   Extend1.IllnessInjury,
                   Extend1.FireExplosion,
                   Extend1.Lopc,
                   COUNT(1) AS [ReportCount],
                   Extend1.CompanyOid,
                   Extend1.[SponsoringDepartmentId],
                   Extend1.SubDepartmentId
            FROM
            (
                SELECT value AS Category,
                       AP.ObservationDate,
                       AP.IsStaff,
                       AP.IllnessInjury,
                       AP.FireExplosion,
                       AP.Lopc,
                       AP.LocationId,
                       AP.OpuId,
                       AP.BuId,
                       AP.LocationPdtId,
                       AP.OpuPdtId,
                       AP.BuPdtId,
                       AP.CompanyOid,
					   AP.[SponsoringDepartmentId],
                       AP.SubDepartmentId
                FROM #tempPotentialIncident AP
                    CROSS APPLY STRING_SPLIT(AP.People, ';')
                WHERE AP.People IS NOT NULL
                      AND AP.People != ''
            ) AS Extend1
                JOIN #tempPICategory tI
                    ON tI.Category = Extend1.Category
            WHERE Extend1.Category != ''
            GROUP BY tI.Category,
                     Extend1.LocationId,
                     Extend1.OpuId,
                     Extend1.BuId,
                     Extend1.LocationPdtId,
                     Extend1.OpuPdtId,
                     Extend1.BuPdtId,
                     Extend1.ObservationDate,
                     Extend1.IsStaff,
                     Extend1.IllnessInjury,
                     Extend1.FireExplosion,
                     Extend1.Lopc,
                     Extend1.CompanyOid,
                     Extend1.[SponsoringDepartmentId],
                     Extend1.SubDepartmentId;

            TRUNCATE TABLE #tempPICategory;
        END;


        -- ******Entity CATEGORY******
        IF NOT EXISTS
        (
            SELECT TOP 1
                   [Type]
            FROM [summary].[PotentialIncidentCategory]
            WHERE [Type] = 'Entity'
        )
        BEGIN
            INSERT INTO #tempPICategory
            (
                Category
            )
            SELECT Category
            FROM
            (
                SELECT DISTINCT
                       (value) AS Category
                FROM dbo.UAUCAnalyticPreprocessing AP
                    CROSS APPLY STRING_SPLIT(AP.Entity, ';')
                WHERE AP.IsDeleted = 0
                      AND AP.Entity IS NOT NULL
                      AND AP.Entity != ''
            ) AS Extend1
            WHERE Extend1.Category != '';

            INSERT INTO [summary].[PotentialIncidentCategory]
            (
                [Type],
                [Name],
                [LocationId],
                [OpuId],
                [BuId],
                [LocationPdtId],
                [OpuPdtId],
                [BuPdtId],
                [ObservationDateTime],
                [IsStaff],
                [IllnessInjury],
                [FireExplosion],
                [Lopc],
                [ReportCount],
                [CompanyOid],
				[SponsoringDepartmentId],
                [SubDepartmentId]
            )
            SELECT 'Entity' AS [Type],
                   tI.Category,
                   Extend1.LocationId,
                   Extend1.OpuId,
                   Extend1.BuId,
                   Extend1.[LocationPdtId],
                   Extend1.[OpuPdtId],
                   Extend1.[BuPdtId],
                   Extend1.ObservationDate,
                   Extend1.IsStaff,
                   Extend1.IllnessInjury,
                   Extend1.FireExplosion,
                   Extend1.Lopc,
                   COUNT(1) AS [ReportCount],
                   Extend1.CompanyOid,
				   Extend1.[SponsoringDepartmentId],
                   Extend1.SubDepartmentId
            FROM
            (
                SELECT value AS Category,
                       AP.ObservationDate,
                       AP.IsStaff,
                       AP.IllnessInjury,
                       AP.FireExplosion,
                       AP.Lopc,
                       AP.LocationId,
                       AP.OpuId,
                       AP.BuId,
                       AP.LocationPdtId,
                       AP.OpuPdtId,
                       AP.BuPdtId,
                       AP.CompanyOid,
					   AP.[SponsoringDepartmentId],
                       AP.SubDepartmentId
                FROM #tempPotentialIncident AP
                    CROSS APPLY STRING_SPLIT(AP.Entity, ';')
                WHERE AP.Entity IS NOT NULL
                      AND AP.Entity != ''
            ) AS Extend1
                JOIN #tempPICategory tI
                    ON tI.Category = Extend1.Category
            WHERE Extend1.Category != ''
            GROUP BY tI.Category,
                     Extend1.LocationId,
                     Extend1.OpuId,
                     Extend1.BuId,
                     Extend1.LocationPdtId,
                     Extend1.OpuPdtId,
                     Extend1.BuPdtId,
                     Extend1.ObservationDate,
                     Extend1.IsStaff,
                     Extend1.IllnessInjury,
                     Extend1.FireExplosion,
                     Extend1.Lopc,
                     Extend1.CompanyOid,
					 Extend1.[SponsoringDepartmentId],
                     Extend1.SubDepartmentId;

            TRUNCATE TABLE #tempPICategory;
        END;


        -- ******Issue CATEGORY******
        IF NOT EXISTS
        (
            SELECT TOP 1
                   [Type]
            FROM [summary].[PotentialIncidentCategory]
            WHERE [Type] = 'Issue'
        )
        BEGIN
            INSERT INTO #tempPICategory
            (
                Category
            )
            SELECT Category
            FROM
            (
                SELECT DISTINCT
                       (value) AS Category
                FROM dbo.UAUCAnalyticPreprocessing AP
                    CROSS APPLY STRING_SPLIT(AP.Issue, ';')
                WHERE AP.IsDeleted = 0
                      AND AP.Issue IS NOT NULL
                      AND AP.Issue != ''
            ) AS Extend1
            WHERE Extend1.Category != '';

            INSERT INTO [summary].[PotentialIncidentCategory]
            (
                [Type],
                [Name],
                [LocationId],
                [OpuId],
                [BuId],
                [LocationPdtId],
                [OpuPdtId],
                [BuPdtId],
                [ObservationDateTime],
                [IsStaff],
                [IllnessInjury],
                [FireExplosion],
                [Lopc],
                [ReportCount],
                [CompanyOid],
				[SponsoringDepartmentId],
                [SubDepartmentId]
            )
            SELECT 'Issue' AS [Type],
                   tI.Category,
                   Extend1.LocationId,
                   Extend1.OpuId,
                   Extend1.BuId,
                   Extend1.LocationPdtId,
                   Extend1.OpuPdtId,
                   Extend1.BuPdtId,
                   Extend1.ObservationDate,
                   Extend1.IsStaff,
                   Extend1.IllnessInjury,
                   Extend1.FireExplosion,
                   Extend1.Lopc,
                   COUNT(1) AS [ReportCount],
                   Extend1.CompanyOid,
				   Extend1.[SponsoringDepartmentId],
                   Extend1.SubDepartmentId
            FROM
            (
                SELECT value AS Category,
                       AP.ObservationDate,
                       AP.IsStaff,
                       AP.IllnessInjury,
                       AP.FireExplosion,
                       AP.Lopc,
                       AP.LocationId,
                       AP.OpuId,
                       AP.BuId,
                       AP.LocationPdtId,
                       AP.OpuPdtId,
                       AP.BuPdtId,
                       AP.CompanyOid,
					   AP.[SponsoringDepartmentId],
                       AP.SubDepartmentId
                FROM #tempPotentialIncident AP
                    CROSS APPLY STRING_SPLIT(AP.Issue, ';')
                WHERE AP.Issue IS NOT NULL
                      AND AP.Issue != ''
            ) AS Extend1
                JOIN #tempPICategory tI
                    ON tI.Category = Extend1.Category
            WHERE Extend1.Category != ''
            GROUP BY tI.Category,
                     Extend1.LocationId,
                     Extend1.OpuId,
                     Extend1.BuId,
                     Extend1.LocationPdtId,
                     Extend1.OpuPdtId,
                     Extend1.BuPdtId,
                     Extend1.ObservationDate,
                     Extend1.IsStaff,
                     Extend1.IllnessInjury,
                     Extend1.FireExplosion,
                     Extend1.Lopc,
                     Extend1.CompanyOid,
					 Extend1.[SponsoringDepartmentId],
                     Extend1.SubDepartmentId;

            TRUNCATE TABLE #tempPICategory;
        END;


        -- ******SpecLocation CATEGORY******
        IF NOT EXISTS
        (
            SELECT TOP 1
                   [Type]
            FROM [summary].[PotentialIncidentCategory]
            WHERE [Type] = 'Location'
        )
        BEGIN
            INSERT INTO #tempPICategory
            (
                Category
            )
            SELECT Category
            FROM
            (
                SELECT DISTINCT
                       (value) AS Category
                FROM dbo.UAUCAnalyticPreprocessing AP
                    CROSS APPLY STRING_SPLIT(AP.SpecLocation, ';')
                WHERE AP.IsDeleted = 0
                      AND AP.SpecLocation IS NOT NULL
                      AND AP.SpecLocation != ''
            ) AS Extend1
            WHERE Extend1.Category != '';

            INSERT INTO [summary].[PotentialIncidentCategory]
            (
                [Type],
                [Name],
                [LocationId],
                [OpuId],
                [BuId],
                [LocationPdtId],
                [OpuPdtId],
                [BuPdtId],
                [ObservationDateTime],
                [IsStaff],
                [IllnessInjury],
                [FireExplosion],
                [Lopc],
                [ReportCount],
                [CompanyOid],
				[SponsoringDepartmentId],
                [SubDepartmentId]
            )
            SELECT 'Location' AS [Type],
                   tI.Category,
                   Extend1.LocationId,
                   Extend1.OpuId,
                   Extend1.BuId,
                   Extend1.LocationPdtId,
                   Extend1.OpuPdtId,
                   Extend1.BuPdtId,
                   Extend1.ObservationDate,
                   Extend1.IsStaff,
                   Extend1.IllnessInjury,
                   Extend1.FireExplosion,
                   Extend1.Lopc,
                   COUNT(1) AS [ReportCount],
                   Extend1.CompanyOid,
				   Extend1.[SponsoringDepartmentId],
                   Extend1.SubDepartmentId
            FROM
            (
                SELECT value AS Category,
                       AP.ObservationDate,
                       AP.IsStaff,
                       AP.IllnessInjury,
                       AP.FireExplosion,
                       AP.Lopc,
                       AP.LocationId,
                       AP.OpuId,
                       AP.BuId,
                       AP.LocationPdtId,
                       AP.OpuPdtId,
                       AP.BuPdtId,
                       AP.CompanyOid,
					   AP.[SponsoringDepartmentId],
                       AP.SubDepartmentId
                FROM #tempPotentialIncident AP
                    CROSS APPLY STRING_SPLIT(AP.SpecLocation, ';')
                WHERE AP.SpecLocation IS NOT NULL
                      AND AP.SpecLocation != ''
            ) AS Extend1
                JOIN #tempPICategory tI
                    ON tI.Category = Extend1.Category
            WHERE Extend1.Category != ''
            GROUP BY tI.Category,
                     Extend1.LocationId,
                     Extend1.OpuId,
                     Extend1.BuId,
                     Extend1.LocationPdtId,
                     Extend1.OpuPdtId,
                     Extend1.BuPdtId,
                     Extend1.ObservationDate,
                     Extend1.IsStaff,
                     Extend1.IllnessInjury,
                     Extend1.FireExplosion,
                     Extend1.Lopc,
                     Extend1.CompanyOid,
					 Extend1.[SponsoringDepartmentId],
                     Extend1.SubDepartmentId;

            TRUNCATE TABLE #tempPICategory;
        END;


        -- ******Activity CATEGORY******
        IF NOT EXISTS
        (
            SELECT TOP 1
                   [Type]
            FROM [summary].[PotentialIncidentCategory]
            WHERE [Type] = 'Activity'
        )
        BEGIN
            INSERT INTO #tempPICategory
            (
                Category
            )
            SELECT Category
            FROM
            (
                SELECT DISTINCT
                       (value) AS Category
                FROM dbo.UAUCAnalyticPreprocessing AP
                    CROSS APPLY STRING_SPLIT(AP.Activity, ';')
                WHERE AP.IsDeleted = 0
                      AND AP.Activity IS NOT NULL
                      AND AP.Activity != ''
            ) AS Extend1
            WHERE Extend1.Category != '';

            INSERT INTO [summary].[PotentialIncidentCategory]
            (
                [Type],
                [Name],
                [LocationId],
                [OpuId],
                [BuId],
                [LocationPdtId],
                [OpuPdtId],
                [BuPdtId],
                [ObservationDateTime],
                [IsStaff],
                [IllnessInjury],
                [FireExplosion],
                [Lopc],
                [ReportCount],
                [CompanyOid],
				[SponsoringDepartmentId],
                [SubDepartmentId]
            )
            SELECT 'Activity' AS [Type],
                   tI.Category,
                   Extend1.LocationId,
                   Extend1.OpuId,
                   Extend1.BuId,
                   Extend1.LocationPdtId,
                   Extend1.OpuPdtId,
                   Extend1.BuPdtId,
                   Extend1.ObservationDate,
                   Extend1.IsStaff,
                   Extend1.IllnessInjury,
                   Extend1.FireExplosion,
                   Extend1.Lopc,
                   COUNT(1) AS [ReportCount],
                   Extend1.CompanyOid,
				   Extend1.[SponsoringDepartmentId],
                   Extend1.SubDepartmentId
            FROM
            (
                SELECT value AS Category,
                       AP.ObservationDate,
                       AP.IsStaff,
                       AP.IllnessInjury,
                       AP.FireExplosion,
                       AP.Lopc,
                       AP.LocationId,
                       AP.OpuId,
                       AP.BuId,
                       AP.LocationPdtId,
                       AP.OpuPdtId,
                       AP.BuPdtId,
                       AP.CompanyOid,
					   AP.[SponsoringDepartmentId],
                       AP.SubDepartmentId
                FROM #tempPotentialIncident AP
                    CROSS APPLY STRING_SPLIT(AP.Activity, ';')
                WHERE AP.Activity IS NOT NULL
                      AND AP.Activity != ''
            ) AS Extend1
                JOIN #tempPICategory tI
                    ON tI.Category = Extend1.Category
            WHERE Extend1.Category != ''
            GROUP BY tI.Category,
                     Extend1.LocationId,
                     Extend1.OpuId,
                     Extend1.BuId,
                     Extend1.LocationPdtId,
                     Extend1.OpuPdtId,
                     Extend1.BuPdtId,
                     Extend1.ObservationDate,
                     Extend1.IsStaff,
                     Extend1.IllnessInjury,
                     Extend1.FireExplosion,
                     Extend1.Lopc,
                     Extend1.CompanyOid,
					 Extend1.[SponsoringDepartmentId],
                     Extend1.SubDepartmentId;

            TRUNCATE TABLE #tempPICategory;
        END;

        DROP TABLE #tempPICategory;
        DROP TABLE #tempPotentialIncident;

    END TRY
    BEGIN CATCH
        SET @ActionStatus = @@ERROR;
        PRINT 'Error: %1!, %2!.[Failed to update data.]';
    END CATCH;
    SET NOCOUNT OFF;
    RETURN @ActionStatus;
END;