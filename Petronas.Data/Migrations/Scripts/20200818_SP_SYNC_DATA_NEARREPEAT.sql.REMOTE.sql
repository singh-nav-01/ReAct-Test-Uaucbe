CREATE PROCEDURE [dbo].[SP_SYNC_DATA_NEARREPEAT]
@StartDate	DATETIME,
@EndDate	DATETIME
AS
BEGIN
DECLARE @ActionStatus integer = 0;
	SET NOCOUNT ON;
	BEGIN TRY
		IF @StartDate IS NULL
		BEGIN
			IF EXISTS (SELECT COUNT(*) FROM [summary].[NearRepeat])
			BEGIN
				TRUNCATE TABLE [summary].[NearRepeat]
			END

			INSERT INTO [summary].[NearRepeat]
            (
                [LocationId],
                [BuId],
                [OpuId],
                [IsUnsafeAct],
                [IsUnsafeCondition],
                [IsSafeAct],
                [ReportCount]
            )
            SELECT [Filter1].[LocationId] AS [LocationId],
                   [Filter1].[BuId] AS [BuId],
                   [Filter1].[OpuId] AS [OpuId],
                   [Filter1].[IsUnsafeAct] AS [IsUnsafeAct],
                   [Filter1].[IsUnsafeCondition] AS [IsUnsafeCondition],
                   [Filter1].[IsSafeAct] AS [IsSafeAct],
                   COUNT(1) AS ReportCount
            FROM
            (
                SELECT [Extent1].[LocationId] AS [LocationId],
                       [Extent1].[IsUnsafeAct] AS [IsUnsafeAct],
                       [Extent1].[IsUnsafeCondition] AS [IsUnsafeCondition],
                       [Extent1].[IsSafeAct] AS [IsSafeAct],
                       [Extent1].[BuId] AS [BuId],
                       [Extent1].[MDEnterpriseId] AS [OpuId],
                       [Extent1].[IsDeleted] AS [IsDeleted1]
                FROM [dbo].[UAUCReport] AS [Extent1]
                    LEFT OUTER JOIN [dbo].[UAUCAnalytic] AS [Extent2]
                        ON [Extent2].[IsDeleted] = 0
                           AND [Extent1].[Id] = [Extent2].[Id]
                WHERE (CASE
                           WHEN ([Extent2].[Id] IS NULL) THEN
                               CAST(NULL AS INT)
                           ELSE
                               CAST([Extent2].[Rid] AS INT)
                       END
                      ) > 0
                      AND [Extent1].[ObservationDateTime] IS NOT NULL
                      AND [Extent1].[Status] IN ( N'Endorsed', N'Closed' )
            ) AS [Filter1]
                LEFT OUTER JOIN [dbo].[MDLocation] AS [Extent3]
                    ON [Extent3].[IsDeleted] = 0
                       AND [Filter1].[LocationId] = [Extent3].[Id]
            WHERE [Filter1].[IsDeleted1] = 0
                  AND NOT (
                              1 = [Extent3].[IsHideForUAUC]
                              AND [Extent3].[IsHideForUAUC] IS NOT NULL
                          )
            GROUP BY [Filter1].[LocationId],
                     [Filter1].[BuId],
                     [Filter1].[OpuId],
                     [Filter1].[IsUnsafeAct],
                     [Filter1].[IsUnsafeCondition],
                     [Filter1].[IsSafeAct];
		END
		ELSE
		    RETURN 1

	END TRY
	BEGIN CATCH
		SET @ActionStatus = @@ERROR
		PRINT 'Error: %1!, %2!.[Failed to update data.]'
	END CATCH
	SET NOCOUNT OFF 
	RETURN @ActionStatus;
END