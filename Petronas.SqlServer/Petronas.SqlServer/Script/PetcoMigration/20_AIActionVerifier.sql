INSERT INTO dbo.ActionVerifiers
(
    Id,
    ActionItemId,
    UserName,
    IsVerified,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt,
    UserId
)
SELECT ap.Id,
       ap.ActionItemId,
       u.UserName,
	   ap.IsVerified,
       ap.IsDeleted,
       '00000000-0000-0000-0000-000000000000',
       ap.InsertedAt,
       '00000000-0000-0000-0000-000000000000',
       ap.UpdatedAt,
       u.Id
FROM IP_Products_HSEOnline_UAUC_Production_20190705_new.dbo.ActionVerifiers ap
    JOIN dbo.AspNetUsers u
        ON 'PETRONAS\' + ap.UserName = u.UserName;

		SELECT * FROM IP_Products_HSEOnline_UAUC_Production_20190705_new.dbo.ActionVerifiers

--SELECT * FROM dbo.AspNetUsers

--SELECT * FROM dbo.ActionItemOtherActionParty