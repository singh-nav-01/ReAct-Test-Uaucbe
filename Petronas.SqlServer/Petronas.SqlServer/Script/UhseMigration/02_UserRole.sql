/***** Step 1. Create temp table *****/
INSERT INTO dbo.AspNetUserRoles
(
    UserId,
    RoleId
)
SELECT uaucUser.Id,
       uaucRole.Id
FROM IP_Products_HSEOnline_Profile_Production.dbo.[User] userHse
    JOIN IP_Products_HSEOnline_Profile_Production.dbo.UserInRoles uir
        ON userHse.Id = uir.UserId
    JOIN IP_Products_HSEOnline_Profile_Production.dbo.Role r
        ON r.Id = uir.RoleId
    JOIN dbo.AspNetRoles uaucRole
        ON uaucRole.Name = RIGHT(r.Description, LEN(r.Description) - CHARINDEX('\', r.Description))COLLATE SQL_Latin1_General_CP1_CI_AS
    JOIN dbo.AspNetUsers uaucUser
        ON uaucUser.Email = userHse.Emails COLLATE SQL_Latin1_General_CP1_CI_AS
WHERE uaucUser.Id NOT IN
      (
          SELECT UserId FROM dbo.AspNetUserRoles
      )
GROUP BY uaucUser.Id,
         uaucRole.Id;

--SELECT Description FROM dbo.AspNetRoles
--ORDER BY Description

--SELECT Description FROM IP_Products_HSEOnline_Profile_Production.dbo.Role
--WHERE Name LIKE '%uauc%' AND Name LIKE  '%pmo%'
--ORDER BY Description

--SELECT * FROM dbo.AspNetUsers
--WHERE Id = '8198d28b-1cd8-4d8d-904d-3d9e3bbbe2a8'

--SELECT u.UserName, r.Name FROM dbo.AspNetUsers u 
--JOIN dbo.AspNetUserRoles uir ON u.Id = uir.UserId
--JOIN dbo.AspNetRoles r ON r.Id = uir.RoleId