IF OBJECT_ID('[dbo].[SP_SYNC_DATA_HAZARD_CATEGORY]', 'P') IS NOT NULL
    DROP PROC [dbo].[SP_SYNC_DATA_HAZARD_CATEGORY];
GO

CREATE PROCEDURE [dbo].[SP_SYNC_DATA_HAZARD_CATEGORY]
AS
BEGIN
    DECLARE @ActionStatus INTEGER = 0;
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (SELECT TOP 1 [Type] FROM [summary].[HazardCategory])
        BEGIN
            TRUNCATE TABLE [summary].[HazardCategory];
        END;

        IF OBJECT_ID('tempdb..#tempHazardCategory') IS NOT NULL
            DROP TABLE #tempHazardCategory;
        CREATE TABLE #tempHazardCategory
        (
            Category NVARCHAR(MAX)
        );

        IF OBJECT_ID('tempdb..#tempHazardChecklist') IS NOT NULL
            DROP TABLE #tempHazardChecklist;

        CREATE TABLE #tempHazardChecklist
        (
            ObservationDate DATETIME NOT NULL,
            IsStaff BIT NOT NULL,
            LocationId UNIQUEIDENTIFIER,
            OpuId UNIQUEIDENTIFIER NOT NULL,
            BuId UNIQUEIDENTIFIER,
            LocationPdtId UNIQUEIDENTIFIER,
            OpuPdtId UNIQUEIDENTIFIER,
            BuPdtId UNIQUEIDENTIFIER,
            ParentChecklistId UNIQUEIDENTIFIER,
            ParentChecklistName NVARCHAR(MAX),
            People NVARCHAR(MAX),
            Entity NVARCHAR(MAX),
            Issue NVARCHAR(MAX),
            SpecLocation NVARCHAR(MAX),
            Activity NVARCHAR(MAX),
            CompanyOid NVARCHAR(4),
            [SponsoringDepartmentId] UNIQUEIDENTIFIER,
            SubDepartmentId UNIQUEIDENTIFIER,
            AiscObservationSource NVARCHAR(MAX)
        );

        INSERT INTO #tempHazardChecklist
        (
            ObservationDate,
            IsStaff,
            LocationId,
            OpuId,
            BuId,
            [LocationPdtId],
            [OpuPdtId],
            [BuPdtId],
            ParentChecklistId,
            ParentChecklistName,
            People,
            Entity,
            Issue,
            SpecLocation,
            Activity,
            CompanyOid,
			[SponsoringDepartmentId],
            SubDepartmentId,
            AiscObservationSource
        )
        SELECT CAST(R.ObservationDateTime AS DATE) AS ObservationDate,
               R.IsStaff,
               R.LocationId,
               R.MDEnterpriseId AS OpuId,
               R.BuId,
               R.[LocationPdtId],
               R.[MDEnterprisePdtId] AS OpuPdtId,
               R.[BuPdtId],
               RC.ParentChecklistId,
               C.[Name] AS ParentChecklistName,
               AP.People,
               AP.Entity,
               AP.Issue,
               AP.SpecLocation,
               AP.Activity,
               R.CompanyOid,
			   R.[SponsoringDepartmentId],
               R.SubDepartmentId,
               R.AiscObservationSource
        FROM dbo.UAUCAnalyticPreprocessing AP
            JOIN [dbo].[UAUCReport] R
                ON AP.Id = R.Id
                   AND AP.IsDeleted = 0
                   AND R.IsDeleted = 0
                   AND R.ObservationDateTime IS NOT NULL
                   AND R.[Status] IN ( N'Endorsed', N'Closed', N'Approved' )
                   AND [R].[IsWFH] = 0
            JOIN
            (
                SELECT ParentChecklistId,
                       UAUCReportId
                FROM [dbo].[UAUCReportChecklist]
                WHERE IsDeleted = 0
                GROUP BY ParentChecklistId,
                         UAUCReportId
            ) AS RC
                ON R.Id = RC.UAUCReportId
            JOIN [dbo].MDChecklist AS C
                ON C.Id = RC.ParentChecklistId
                   AND C.IsDeleted = 0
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
            FROM [summary].[HazardCategory]
            WHERE [Type] = 'People'
        )
        BEGIN
            INSERT INTO #tempHazardCategory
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

            INSERT INTO [summary].[HazardCategory]
            (
                [Type],
                [Name],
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
                [ReportCount],
                [CompanyOid],
			    [SponsoringDepartmentId],
                [SubDepartmentId],
                [AiscObservationSource]
            )
            SELECT 'People' AS [Type],
                   tI.Category AS [Name],
                   Extend1.ObservationDate,
                   Extend1.IsStaff,
                   Extend1.LocationId,
                   Extend1.OpuId,
                   Extend1.BuId,
                   Extend1.LocationPdtId,
                   Extend1.OpuPdtId,
                   Extend1.BuPdtId,
                   Extend1.ParentChecklistId,
                   Extend1.ParentChecklistName,
                   COUNT(1) AS [ReportCount],
                   Extend1.CompanyOid,
			       Extend1.[SponsoringDepartmentId],
                   Extend1.SubDepartmentId,
                   Extend1.AiscObservationSource
            FROM
            (
                SELECT value AS Category,
                       AP.ObservationDate,
                       AP.IsStaff,
                       AP.LocationId,
                       AP.OpuId,
                       AP.BuId,
                       AP.LocationPdtId,
                       AP.OpuPdtId,
                       AP.BuPdtId,
                       AP.ParentChecklistId,
                       AP.ParentChecklistName,
                       AP.CompanyOid,
					   AP.[SponsoringDepartmentId],
                       AP.SubDepartmentId,
                       AP.AiscObservationSource
                FROM #tempHazardChecklist AP
                    CROSS APPLY STRING_SPLIT(AP.People, ';')
                WHERE AP.People IS NOT NULL
                      AND AP.People != ''
            ) AS Extend1
                JOIN #tempHazardCategory tI
                    ON tI.Category = Extend1.Category
            WHERE Extend1.Category != ''
            GROUP BY tI.Category,
                     Extend1.ObservationDate,
                     Extend1.IsStaff,
                     Extend1.LocationId,
                     Extend1.OpuId,
                     Extend1.BuId,
                     Extend1.LocationPdtId,
                     Extend1.OpuPdtId,
                     Extend1.BuPdtId,
                     Extend1.ParentChecklistId,
                     Extend1.ParentChecklistName,
                     Extend1.CompanyOid,
                     Extend1.[SponsoringDepartmentId],
                     Extend1.SubDepartmentId,
                     Extend1.AiscObservationSource;

            TRUNCATE TABLE #tempHazardCategory;
        END;


        -- ******Entity CATEGORY******
        IF NOT EXISTS
        (
            SELECT TOP 1
                   [Type]
            FROM [summary].[HazardCategory]
            WHERE [Type] = 'Entity'
        )
        BEGIN
            INSERT INTO #tempHazardCategory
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

            INSERT INTO [summary].[HazardCategory]
            (
                [Type],
                [Name],
                [ObservationDateTime],
                IsStaff,
                [LocationId],
                [OpuId],
                [BuId],
                [LocationPdtId],
                [OpuPdtId],
                [BuPdtId],
                [ParentChecklistId],
                [ParentChecklistName],
                [ReportCount],
                [CompanyOid],
				[SponsoringDepartmentId],
                [SubDepartmentId],
                [AiscObservationSource]
            )
            SELECT 'Entity' AS [Type],
                   tI.Category AS [Name],
                   Extend1.ObservationDate,
                   Extend1.IsStaff,
                   Extend1.LocationId,
                   Extend1.OpuId,
                   Extend1.BuId,
                   Extend1.LocationPdtId,
                   Extend1.OpuPdtId,
                   Extend1.BuPdtId,
                   Extend1.ParentChecklistId,
                   Extend1.ParentChecklistName,
                   COUNT(1) AS [ReportCount],
                   Extend1.CompanyOid,
                   Extend1.[SponsoringDepartmentId],
                   Extend1.SubDepartmentId,
                   Extend1.AiscObservationSource
            FROM
            (
                SELECT value AS Category,
                       AP.ObservationDate,
                       AP.IsStaff,
                       AP.LocationId,
                       AP.OpuId,
                       AP.BuId,
                       AP.LocationPdtId,
                       AP.OpuPdtId,
                       AP.BuPdtId,
                       AP.ParentChecklistId,
                       AP.ParentChecklistName,
                       AP.CompanyOid,
                       AP.[SponsoringDepartmentId],
                       AP.SubDepartmentId,
                       AP.AiscObservationSource
                FROM #tempHazardChecklist AP
                    CROSS APPLY STRING_SPLIT(AP.Entity, ';')
                WHERE AP.Entity IS NOT NULL
                      AND AP.Entity != ''
            ) AS Extend1
                JOIN #tempHazardCategory tI
                    ON tI.Category = Extend1.Category
            WHERE Extend1.Category != ''
            GROUP BY tI.Category,
                     Extend1.ObservationDate,
                     Extend1.IsStaff,
                     Extend1.LocationId,
                     Extend1.OpuId,
                     Extend1.BuId,
                     Extend1.LocationPdtId,
                     Extend1.OpuPdtId,
                     Extend1.BuPdtId,
                     Extend1.ParentChecklistId,
                     Extend1.ParentChecklistName,
                     Extend1.CompanyOid,
                     Extend1.[SponsoringDepartmentId],
                     Extend1.SubDepartmentId,
                     Extend1.AiscObservationSource;

            TRUNCATE TABLE #tempHazardCategory;
        END;


        -- ******Issue CATEGORY******
        IF NOT EXISTS
        (
            SELECT TOP 1
                   [Type]
            FROM [summary].[HazardCategory]
            WHERE [Type] = 'Issue'
        )
        BEGIN
            INSERT INTO #tempHazardCategory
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

            INSERT INTO [summary].[HazardCategory]
            (
                [Type],
                [Name],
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
                [ReportCount],
                [CompanyOid],
				[SponsoringDepartmentId],
                [SubDepartmentId],
                [AiscObservationSource]
            )
            SELECT 'Issue' AS [Type],
                   tI.Category AS [Name],
                   Extend1.ObservationDate,
                   Extend1.IsStaff,
                   Extend1.LocationId,
                   Extend1.OpuId,
                   Extend1.BuId,
                   Extend1.LocationPdtId,
                   Extend1.OpuPdtId,
                   Extend1.BuPdtId,
                   Extend1.ParentChecklistId,
                   Extend1.ParentChecklistName,
                   COUNT(1) AS [ReportCount],
                   Extend1.CompanyOid,
                   Extend1.[SponsoringDepartmentId],
                   Extend1.SubDepartmentId,
                   Extend1.AiscObservationSource
            FROM
            (
                SELECT value AS Category,
                       AP.ObservationDate,
                       AP.IsStaff,
                       AP.LocationId,
                       AP.OpuId,
                       AP.BuId,
                       AP.LocationPdtId,
                       AP.OpuPdtId,
                       AP.BuPdtId,
                       AP.ParentChecklistId,
                       AP.ParentChecklistName,
                       AP.CompanyOid,
                       AP.[SponsoringDepartmentId],
                       AP.SubDepartmentId,
                       AP.AiscObservationSource
                FROM #tempHazardChecklist AP
                    CROSS APPLY STRING_SPLIT(AP.Issue, ';')
                WHERE AP.Issue IS NOT NULL
                      AND AP.Issue != ''
            ) AS Extend1
                JOIN #tempHazardCategory tI
                    ON tI.Category = Extend1.Category
            WHERE Extend1.Category != ''
            GROUP BY tI.Category,
                     Extend1.ObservationDate,
                     Extend1.IsStaff,
                     Extend1.LocationId,
                     Extend1.OpuId,
                     Extend1.BuId,
                     Extend1.LocationPdtId,
                     Extend1.OpuPdtId,
                     Extend1.BuPdtId,
                     Extend1.ParentChecklistId,
                     Extend1.ParentChecklistName,
                     Extend1.CompanyOid,
                     Extend1.[SponsoringDepartmentId],
                     Extend1.SubDepartmentId,
                     Extend1.AiscObservationSource;

            TRUNCATE TABLE #tempHazardCategory;
        END;


        -- ******SpecLocation CATEGORY******
        IF NOT EXISTS
        (
            SELECT TOP 1
                   [Type]
            FROM [summary].[HazardCategory]
            WHERE [Type] = 'Location'
        )
        BEGIN
            INSERT INTO #tempHazardCategory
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

            INSERT INTO [summary].[HazardCategory]
            (
                [Type],
                [Name],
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
                [ReportCount],
                [CompanyOid],
				[SponsoringDepartmentId],
                [SubDepartmentId],
                [AiscObservationSource]
            )
            SELECT 'Location' AS [Type],
                   tI.Category AS [Name],
                   Extend1.ObservationDate,
                   Extend1.IsStaff,
                   Extend1.LocationId,
                   Extend1.OpuId,
                   Extend1.BuId,
                   Extend1.LocationPdtId,
                   Extend1.OpuPdtId,
                   Extend1.BuPdtId,
                   Extend1.ParentChecklistId,
                   Extend1.ParentChecklistName,
                   COUNT(1) AS [ReportCount],
                   Extend1.CompanyOid,
                   Extend1.[SponsoringDepartmentId],
                   Extend1.SubDepartmentId,
                   Extend1.AiscObservationSource
            FROM
            (
                SELECT value AS Category,
                       AP.ObservationDate,
                       AP.IsStaff,
                       AP.LocationId,
                       AP.OpuId,
                       AP.BuId,
                       AP.LocationPdtId,
                       AP.OpuPdtId,
                       AP.BuPdtId,
                       AP.ParentChecklistId,
                       AP.ParentChecklistName,
                       AP.CompanyOid,
                       AP.[SponsoringDepartmentId],
                       AP.SubDepartmentId,
                       AP.AiscObservationSource
                FROM #tempHazardChecklist AP
                    CROSS APPLY STRING_SPLIT(AP.SpecLocation, ';')
                WHERE AP.SpecLocation IS NOT NULL
                      AND AP.SpecLocation != ''
            ) AS Extend1
                JOIN #tempHazardCategory tI
                    ON tI.Category = Extend1.Category
            WHERE Extend1.Category != ''
            GROUP BY tI.Category,
                     Extend1.ObservationDate,
                     Extend1.IsStaff,
                     Extend1.LocationId,
                     Extend1.OpuId,
                     Extend1.BuId,
                     Extend1.LocationPdtId,
                     Extend1.OpuPdtId,
                     Extend1.BuPdtId,
                     Extend1.ParentChecklistId,
                     Extend1.ParentChecklistName,
                     Extend1.CompanyOid,
                     Extend1.[SponsoringDepartmentId],
                     Extend1.SubDepartmentId,
                     Extend1.AiscObservationSource;

            TRUNCATE TABLE #tempHazardCategory;
        END;


        -- ******Activity CATEGORY******
        IF NOT EXISTS
        (
            SELECT TOP 1
                   [Type]
            FROM [summary].[HazardCategory]
            WHERE [Type] = 'Activity'
        )
        BEGIN
            INSERT INTO #tempHazardCategory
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

            INSERT INTO [summary].[HazardCategory]
            (
                [Type],
                [Name],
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
                [ReportCount],
                [CompanyOid],
				[SponsoringDepartmentId],
                [SubDepartmentId],
                [AiscObservationSource]
            )
            SELECT 'Activity' AS [Type],
                   tI.Category AS [Name],
                   Extend1.ObservationDate,
                   Extend1.IsStaff,
                   Extend1.LocationId,
                   Extend1.OpuId,
                   Extend1.BuId,
                   Extend1.LocationPdtId,
                   Extend1.OpuPdtId,
                   Extend1.BuPdtId,
                   Extend1.ParentChecklistId,
                   Extend1.ParentChecklistName,
                   COUNT(1) AS [ReportCount],
                   Extend1.CompanyOid,
                   Extend1.[SponsoringDepartmentId],
                   Extend1.SubDepartmentId,
                   Extend1.AiscObservationSource
            FROM
            (
                SELECT value AS Category,
                       AP.ObservationDate,
                       AP.IsStaff,
                       AP.LocationId,
                       AP.OpuId,
                       AP.BuId,
                       AP.LocationPdtId,
                       AP.OpuPdtId,
                       AP.BuPdtId,
                       AP.ParentChecklistId,
                       AP.ParentChecklistName,
                       AP.CompanyOid,
                       AP.[SponsoringDepartmentId],
                       AP.SubDepartmentId,
                       AP.AiscObservationSource
                FROM #tempHazardChecklist AP
                    CROSS APPLY STRING_SPLIT(AP.Activity, ';')
                WHERE AP.Activity IS NOT NULL
                      AND AP.Activity != ''
            ) AS Extend1
                JOIN #tempHazardCategory tI
                    ON tI.Category = Extend1.Category
            WHERE Extend1.Category != ''
            GROUP BY tI.Category,
                     Extend1.ObservationDate,
                     Extend1.IsStaff,
                     Extend1.LocationId,
                     Extend1.OpuId,
                     Extend1.BuId,
                     Extend1.LocationPdtId,
                     Extend1.OpuPdtId,
                     Extend1.BuPdtId,
                     Extend1.ParentChecklistId,
                     Extend1.ParentChecklistName,
                     Extend1.CompanyOid,
                     Extend1.[SponsoringDepartmentId],
                     Extend1.SubDepartmentId,
                     Extend1.AiscObservationSource;

            TRUNCATE TABLE #tempHazardCategory;
        END;

        DROP TABLE #tempHazardCategory;
        DROP TABLE #tempHazardChecklist;

    END TRY
    BEGIN CATCH
        SET @ActionStatus = @@ERROR;
        PRINT 'Error: %1!, %2!.[Failed to update data.]';
    END CATCH;
    SET NOCOUNT OFF;
    RETURN @ActionStatus;
END;