IF OBJECT_ID('[dbo].[SP_SYNC_DATA_MANHOURS]', 'P') IS NOT NULL
    DROP PROC [dbo].[SP_SYNC_DATA_MANHOURS];
GO

CREATE PROCEDURE [dbo].[SP_SYNC_DATA_MANHOURS]
AS
BEGIN
    DECLARE @ActionStatus INTEGER = 0;
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (SELECT TOP 1 Id FROM summary.Manhour)
        BEGIN
            TRUNCATE TABLE summary.Manhour;
        END;

        INSERT INTO summary.Manhour
        (
            Year,
            Month,
            IsStaff,
            OpuId,
            BuId,
            TotalUnsafeAct,
            TotalUnsafeCondition,
            TotalSafeAct,
            TotalManhour,
            UaPer1000Manhours,
            UcPer1000Manhours,
            SaPer1000Manhours
        )
        SELECT R.[Year],
               R.[Month],
               R.[IsStaff],
               R.OpuId,
               R.BuId,
               R.TotalUnsafeAct,
               R.TotalUnsafeCondition,
               R.TotalSafeAct,
               M.TotalManhour,
               CAST(ROUND(R.TotalUnsafeAct / M.TotalManhour * 1000, 2) AS NUMERIC(36, 2)) AS UaPer1000Manhours,
               CAST(ROUND(R.TotalUnsafeCondition / M.TotalManhour * 1000, 2) AS NUMERIC(36, 2)) AS UcPer1000Manhours,
               CAST(ROUND(R.TotalSafeAct / M.TotalManhour * 1000, 2) AS NUMERIC(36, 2)) AS SaPer1000Manhours
        FROM(
        (
            -- Calculate report in [UAUCReport]
            SELECT S.[Month],
                   S.[Year],
                   S.[IsStaff],
                   S.[OpuId],
                   S.[BuId],
                   SUM(   CASE
                              WHEN S.[HazardClassification] = 'Unsafe Act' THEN
                                  1
                              ELSE
                                  0
                          END
                      ) AS [TotalUnsafeAct],
                   SUM(   CASE
                              WHEN S.[HazardClassification] = 'Unsafe Condition' THEN
                                  1
                              ELSE
                                  0
                          END
                      ) AS [TotalUnsafeCondition],
                   SUM(   CASE
                              WHEN S.[HazardClassification] = 'Safe Act' THEN
                                  1
                              ELSE
                                  0
                          END
                      ) AS [TotalSafeAct]
            FROM
            (
                SELECT MONTH(R.ObservationDateTime) AS [Month],
                       YEAR(R.ObservationDateTime) AS [Year],
                       R.[IsStaff],
                       R.[LocationId],
                       R.[MDEnterpriseId] AS [OpuId],
                       R.[BuId],
                       CASE
                           WHEN R.[IsUnsafeAct] = 1 THEN
                               'Unsafe Act'
                           WHEN R.[IsUnsafeCondition] = 1 THEN
                               'Unsafe Condition'
                           WHEN R.[IsSafeAct] = 1 THEN
                               'Safe Act'
                           ELSE
                               ''
                       END AS [HazardClassification]
                FROM [dbo].[UAUCReport] AS R
                    LEFT JOIN dbo.MDLocation L
                        ON R.LocationId = L.Id
                           AND L.IsDeleted = 0
                           AND R.IsDeleted = 0
                           AND [R].[IsWFH] = 0
                WHERE R.ObservationDateTime IS NOT NULL
                      AND R.[Status] IN ( N'Endorsed', N'Closed', N'Approved' )
                      AND
                      (
                          R.[IsUnsafeAct] = 1
                          OR R.[IsUnsafeCondition] = 1
                          OR R.[IsSafeAct] = 1
                      )
                      AND
                      (
                          L.IsHideForUAUC IS NULL
                          OR L.IsHideForUAUC = 0
                      )
            ) AS S
            GROUP BY S.[Month],
                     S.[Year],
                     S.[IsStaff],
                     S.[LocationId],
                     S.[OpuId],
                     S.[BuId]
        ) AS R
            INNER JOIN
            (
                -- Calculate TotalManhour from [UAUCManhour]
                SELECT M.[Month],
                       M.[Year],
                       M.[OpuId],
                       M.[BuId],
                       SUM(M.[KpiValue]) AS [TotalManhour]
                FROM [dbo].[UAUCManhour] AS M
                WHERE M.IsDeleted = 0
                      AND M.Kpi = 'Total Man-Hours Worked'
                GROUP BY M.[Month],
                         M.[Year],
                         M.[OpuId],
                         M.[BuId]
            ) AS M
                ON R.[Month] = M.[Month]
                   AND R.[Year] = M.[Year]
                   AND R.[OpuId] = M.[OpuId]
                   AND R.[BuId] = M.[BuId])
        WHERE M.TotalManhour IS NOT NULL;
    END TRY
    BEGIN CATCH
        SET @ActionStatus = @@ERROR;
        PRINT 'Error: %1!, %2!.[Failed to update data.]';
    END CATCH;
    SET NOCOUNT OFF;
    RETURN @ActionStatus;
END;