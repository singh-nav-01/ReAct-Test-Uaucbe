-- EXEC SP_SYNC_DATA_HAZARD_EXTENSION NULL

IF OBJECT_ID('[dbo].[SP_SYNC_DATA_HAZARD_EXTENSION]', 'P') IS NOT NULL
    DROP PROC [dbo].[SP_SYNC_DATA_HAZARD_EXTENSION];
GO

CREATE PROCEDURE [dbo].[SP_SYNC_DATA_HAZARD_EXTENSION] @StartDate DATETIME
AS
BEGIN
    DECLARE @ActionStatus INTEGER = 0;
    SET NOCOUNT ON;
    BEGIN TRY
        IF @StartDate IS NULL
        BEGIN
            IF EXISTS (SELECT TOP 1 Id FROM [summary].[HazardExtension])
            BEGIN
                TRUNCATE TABLE [summary].[HazardExtension];
            END;

            INSERT INTO [summary].[HazardExtension]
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
                [ChecklistId],
                [ChecklistName],
                [HazardClassification],
                [ReportCount],
                [CompanyOid],
				[SponsoringDepartmentId],
                [SubDepartmentId],
                [AiscObservationSource]
            )
            SELECT CAST(R.ObservationDateTime AS DATE) AS ObservationDate,
                   R.IsStaff,
                   R.LocationId,
                   R.MDEnterpriseId AS OpuId,
                   R.BuId,
                   R.LocationPdtId,
                   R.MDEnterprisePdtId AS OpuId,
                   R.BuPdtId,
                   RC.ParentChecklistId,
                   RTRIM(LTRIM(C.[Name])) AS ParentChecklistName,
                   RC.ChecklistId,
                   RTRIM(LTRIM(D.[Name])) AS ChecklistName,
                   CASE
                       WHEN R.IsUnsafeAct = 1 THEN
                           'Unsafe Act'
                       WHEN R.IsUnsafeCondition = 1 THEN
                           'Unsafe Condition'
                       WHEN R.IsSafeAct = 1 THEN
                           'Safe Act'
                       ELSE
                           ''
                   END AS [HazardClassification],
                   COUNT(1) AS ReportCount,
                   R.CompanyOid,
				   R.[SponsoringDepartmentId],
                   R.SubDepartmentId,
                   R.AiscObservationSource
            FROM
            (
                SELECT ParentChecklistId,
                       UAUCReportId,
                       ChecklistId
                FROM [dbo].[UAUCReportChecklist]
                WHERE IsDeleted = 0
                GROUP BY ParentChecklistId,
                         UAUCReportId,
                         ChecklistId
            ) AS RC
                JOIN [dbo].[UAUCReport] R
                    ON RC.UAUCReportId = R.Id
                       AND R.IsDeleted = 0
                       AND R.ObservationDateTime IS NOT NULL
                       AND R.[Status] IN ( N'Endorsed', N'Closed', N'Approved' )
                       AND [R].[IsWFH] = 0
                JOIN [dbo].MDChecklist C
                    ON C.Id = RC.ParentChecklistId
                       AND C.IsDeleted = 0
                JOIN [dbo].MDChecklist D
                    ON D.Id = RC.ChecklistId
                       AND C.IsDeleted = 0       
                LEFT JOIN dbo.MDLocation L
                    ON R.LocationId = L.Id
                       AND L.IsDeleted = 0
            WHERE (
                      L.IsHideForUAUC IS NULL
                      OR L.IsHideForUAUC = 0
                  )
            GROUP BY CAST(R.ObservationDateTime AS DATE),
                     R.IsStaff,
                     R.LocationId,
                     R.MDEnterpriseId,
                     R.BuId,
                     R.LocationPdtId,
                     R.MDEnterprisePdtId,
                     R.BuPdtId,
                     RTRIM(LTRIM(C.[Name])),
                     RC.ChecklistId,
                     RTRIM(LTRIM(D.[Name])),
                     CASE
                         WHEN R.IsUnsafeAct = 1 THEN
                             'Unsafe Act'
                         WHEN R.IsUnsafeCondition = 1 THEN
                             'Unsafe Condition'
                         WHEN R.IsSafeAct = 1 THEN
                             'Safe Act'
                         ELSE
                             ''
                     END,
                     RC.ParentChecklistId,
                     R.CompanyOid,
					 R.[SponsoringDepartmentId],
                     R.SubDepartmentId,
                     R.AiscObservationSource;
        END;
        ELSE
        BEGIN
            DECLARE @ObservationDateTbl TABLE
            (
                ObservationDate DATETIME
            );

            INSERT INTO @ObservationDateTbl
            (
                ObservationDate
            )
            SELECT DISTINCT
                   (CAST(ObservationDateTime AS DATE))
            FROM [dbo].[UAUCReport]
            WHERE UpdatedAt >= @StartDate;

            IF EXISTS (SELECT TOP 1 ObservationDate FROM @ObservationDateTbl)
            BEGIN
                MERGE [summary].[HazardExtension] AS [T]
                USING
                (
                    SELECT CAST(R.ObservationDateTime AS DATE) AS ObservationDate,
                           R.IsStaff,
                           R.LocationId,
                           R.MDEnterpriseId AS OpuId,
                           R.BuId,
                           R.LocationPdtId,
                           R.MDEnterprisePdtId AS OpuPdtId,
                           R.BuPdtId,
                           RC.ParentChecklistId,
                           RTRIM(LTRIM(C.[Name])) AS ParentChecklistName,
                           RC.ChecklistId,
                           RTRIM(LTRIM(D.[Name])) AS ChecklistName,
                           CASE
                               WHEN R.IsUnsafeAct = 1 THEN
                                   'Unsafe Act'
                               WHEN R.IsUnsafeCondition = 1 THEN
                                   'Unsafe Condition'
                               WHEN R.IsSafeAct = 1 THEN
                                   'Safe Act'
                               ELSE
                                   ''
                           END AS [HazardClassification],
                           COUNT(1) AS ReportCount,
                           R.CompanyOid,
						   R.[SponsoringDepartmentId],
                           R.SubDepartmentId,
                           R.AiscObservationSource
                    FROM
                (
                    SELECT ParentChecklistId,
                           UAUCReportId,
                           ChecklistId
                    FROM [dbo].[UAUCReportChecklist]
                    WHERE IsDeleted = 0
                    GROUP BY ParentChecklistId,
                             UAUCReportId,
                             ChecklistId
                ) AS RC
                        JOIN [dbo].[UAUCReport] R
                            ON RC.UAUCReportId = R.Id
                               AND R.IsDeleted = 0
                               AND R.ObservationDateTime IS NOT NULL
                               AND R.[Status] IN ( N'Endorsed', N'Closed', N'Approved' )
                               AND [R].[IsWFH] = 0
                        JOIN [dbo].MDChecklist C
                            ON C.Id = RC.ParentChecklistId
                               AND C.IsDeleted = 0
                         JOIN [dbo].MDChecklist D
                            ON D.Id = RC.ChecklistId
                                AND C.IsDeleted = 0
                        LEFT JOIN dbo.MDLocation L
                            ON R.LocationId = L.Id
                               AND L.IsDeleted = 0
                    WHERE (
                              L.IsHideForUAUC IS NULL
                              OR L.IsHideForUAUC = 0
                          )
                          AND CAST(R.ObservationDateTime AS DATE)IN
                              (
                                  SELECT ObservationDate FROM @ObservationDateTbl
                              )
                    GROUP BY CAST(R.ObservationDateTime AS DATE),
                             R.IsStaff,
                             R.LocationId,
                             R.MDEnterpriseId,
                             R.BuId,
                             R.LocationPdtId,
                             R.MDEnterprisePdtId,
                             R.BuPdtId,
                             RTRIM(LTRIM(C.[Name])),
                             RC.ChecklistId,
                             RTRIM(LTRIM(D.[Name])),
                             CASE
                                 WHEN R.IsUnsafeAct = 1 THEN
                                     'Unsafe Act'
                                 WHEN R.IsUnsafeCondition = 1 THEN
                                     'Unsafe Condition'
                                 WHEN R.IsSafeAct = 1 THEN
                                     'Safe Act'
                                 ELSE
                                     ''
                             END,
                             RC.ParentChecklistId,
                             R.CompanyOid,
							 R.[SponsoringDepartmentId],
                             R.SubDepartmentId,
                             R.AiscObservationSource
                ) AS [S]
                ON [T].[ObservationDateTime] = [S].[ObservationDate]
                   AND [T].IsStaff = [S].IsStaff
                   AND [T].[LocationId] = [S].[LocationId]
                   AND [T].[OpuId] = [S].[OpuId]
                   AND [T].[BuId] = [S].[BuId]
                   AND [T].[LocationPdtId] = [S].[LocationPdtId]
                   AND [T].[OpuPdtId] = [S].[OpuPdtId]
                   AND [T].[BuPdtId] = [S].[BuPdtId]
                   AND [T].[ParentChecklistId] = [S].[ParentChecklistId]
                   AND [T].[ParentChecklistName] = [S].[ParentChecklistName]
                   AND [T].[ChecklistId]= [S].[ChecklistId]
                   AND [T].[ChecklistName]= [S].[ChecklistName]
                   AND [T].[HazardClassification] = [S].[HazardClassification]
                   AND [T].[CompanyOid] = [S].[CompanyOid]
                   AND [T].[SponsoringDepartmentId] = [S].[SponsoringDepartmentId]				   
                   AND [T].[SubDepartmentId] = [S].[SubDepartmentId]
                   AND [T].[AiscObservationSource] = [S].[AiscObservationSource]
                WHEN MATCHED AND (
                                     [T].ReportCount != [S].ReportCount
                                     OR [S].ReportCount IS NULL
                                 ) THEN
                    UPDATE SET [T].ReportCount = [S].ReportCount
                WHEN NOT MATCHED BY TARGET THEN
                    INSERT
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
                        [ChecklistId],
                        [ChecklistName],
                        [HazardClassification],
                        [ReportCount],
                        [CompanyOid],
						[SponsoringDepartmentId],
                        [SubDepartmentId],
                        [AiscObservationSource]
                    )
                    VALUES
                    ([S].[ObservationDate], [S].IsStaff, [S].[LocationId], [S].[OpuId], [S].[BuId],
                     [S].[LocationPdtId], [S].[OpuPdtId], [S].[BuPdtId], [S].[ParentChecklistId],
                     [S].[ParentChecklistName],[S].[ChecklistId],[S].[ChecklistName],
                     [S].[HazardClassification], [S].[ReportCount],
                     [S].[CompanyOid],[S].[SponsoringDepartmentId],[S].[SubDepartmentId],[S].[AiscObservationSource])
                WHEN NOT MATCHED BY SOURCE AND CAST([T].ObservationDateTime AS DATE)IN
                                               (
                                                   SELECT ObservationDate FROM @ObservationDateTbl
                                               ) THEN
                    DELETE;
            END;
        END;

    END TRY
    BEGIN CATCH
        SET @ActionStatus = @@ERROR;
        PRINT 'Error: %1!, %2!.[Failed to update data.]';
    END CATCH;
    SET NOCOUNT OFF;
    RETURN @ActionStatus;
END;