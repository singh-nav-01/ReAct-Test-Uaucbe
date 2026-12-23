INSERT INTO dbo.ActionItemRecommendedLocation
(
    Id,
    ActionItemId,
    LocationId,
    IsORCF,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt
)
SELECT l.Id,
       l.ActionItemId,
       l.LocationId,
       l.IsORCF,
       l.IsDeleted,
       '00000000-0000-0000-0000-000000000000',
       l.InsertedAt,
       '00000000-0000-0000-0000-000000000000',
       l.UpdatedAt
FROM IP_Products_HSEOnline_UAUC_Production_20190705_new.dbo.ActionItemRecommendedLocation l
WHERE l.ActionItemId IN
      (
          SELECT Id FROM dbo.ActionItem
      )
      AND l.Id NOT IN
          (
              SELECT Id FROM ActionItemRecommendedLocation
          );

--SELECT * FROM dbo.AspNetUsers
