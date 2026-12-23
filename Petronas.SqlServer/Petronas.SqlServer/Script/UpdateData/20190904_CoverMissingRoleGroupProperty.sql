DECLARE @InsertedAt DATETIME
SET @InsertedAt = GETDATE()

INSERT INTO dbo.MDRoleGroupProperty
(
    Id,
    Name,
    Description,
    RoleId,
    MDEnterpriseId,
    MDLocationId,
    IsActive,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt
)
SELECT NEWID(),
       e.Name + ' - ' + r.Name,
       e.Name + ' - ' + r.Name,
       r.Id,
       e.Id,
       NULL,
       1,
       0,
       e.InsertedById,
       @InsertedAt,
       e.UpdatedById,
       @InsertedAt
FROM dbo.AspNetRoles r
    LEFT JOIN dbo.MDEnterprise e
        ON 1 = 1
WHERE NOT EXISTS
(
    SELECT *
    FROM dbo.MDRoleGroupProperty original
    WHERE r.Id = original.RoleId
          AND e.Id = original.MDEnterpriseId
          AND original.IsActive = 1
          AND original.IsDeleted = 0
);

INSERT INTO dbo.RoleGroupPropertyUserMapping
(
    Id,
    UserId,
    RoleGroupPropertyId,
    IsActive,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt
)
SELECT NEWID(),
       Expected.UserId,
       rgp.Id,
       1,
       0,
       '00000000-0000-0000-0000-000000000000',
       @InsertedAt,
       '00000000-0000-0000-0000-000000000000',
       @InsertedAt
FROM
(
    SELECT ur.UserId,
           ur.RoleId,
           um.MDEnterpriseId
    FROM dbo.AspNetUserRoles ur
        JOIN dbo.MDEnterpriseUserMapping um
            ON ur.UserId = um.UserId
               --WHERE ur.RoleId = '9C0BCD96-E157-4E8A-BAD2-B11C17037F5D'
               AND um.IsActive = 1
               AND um.IsDeleted = 0
) AS Expected
    LEFT JOIN
    (
        SELECT ru.UserId,
               r.RoleId,
               r.MDEnterpriseId
        FROM dbo.MDRoleGroupProperty r
            JOIN dbo.RoleGroupPropertyUserMapping ru
                ON r.Id = ru.RoleGroupPropertyId
                   --WHERE r.RoleId = '9C0BCD96-E157-4E8A-BAD2-B11C17037F5D'
                   AND r.IsActive = 1
                   AND r.IsDeleted = 0
                   AND ru.IsActive = 1
                   AND ru.IsDeleted = 0
        GROUP BY ru.UserId,
                 r.RoleId,
                 r.MDEnterpriseId
    ) AS Actual
        ON Actual.MDEnterpriseId = Expected.MDEnterpriseId
           AND Actual.UserId = Expected.UserId
		   AND Actual.RoleId = Expected.RoleId
    JOIN dbo.MDEnterprise e
        ON e.Id = Expected.MDEnterpriseId
    JOIN dbo.MDRoleGroupProperty rgp
        ON Expected.RoleId = rgp.RoleId
           AND Expected.MDEnterpriseId = rgp.MDEnterpriseId
WHERE Actual.UserId IS NULL
      AND (e.EnterpriseParentId = 'D895BDF3-EE27-4E7A-AC25-3976F73E0269' OR e.EnterpriseParentId = '493CCC70-9BA3-492B-974E-72501751452C' OR e.EnterpriseParentId = 'D8686AEA-5536-46B4-BDBA-76A059B99533')
	  AND rgp.Id IN ((SELECT MAX(Id) FROM dbo.MDRoleGroupProperty WHERE IsActive = 1 AND IsDeleted = 0 GROUP BY RoleId, MDEnterpriseId)) GROUP BY Expected.UserId,
         rgp.Id;
	  
INSERT INTO dbo.MDRoleGroupProperty
(
    Id,
    Name,
    Description,
    RoleId,
    MDEnterpriseId,
    MDLocationId,
    IsActive,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt
)
SELECT NEWID(),
       l.Name + ' - ' + 'Endorser',
       l.Name + ' - ' + 'Endorser',
       'B1C444EE-5A6E-4C3E-863E-FB8C1D481776',
       e.Id,
       l.Id,
       1,
       0,
       e.InsertedById,
       @InsertedAt,
       e.UpdatedById,
       @InsertedAt
FROM dbo.MDEnterprise e
    JOIN dbo.MDLocation l
        ON e.Id = l.MDEnterpriseId
WHERE NOT EXISTS
(
    SELECT *
    FROM dbo.MDRoleGroupProperty original
    WHERE original.RoleId = 'B1C444EE-5A6E-4C3E-863E-FB8C1D481776'
          AND e.Id = original.MDEnterpriseId
          AND original.MDLocationId = l.Id
          AND original.IsActive = 1
          AND original.IsDeleted = 0
)
      AND (e.EnterpriseParentId = 'D895BDF3-EE27-4E7A-AC25-3976F73E0269' OR e.EnterpriseParentId = '493CCC70-9BA3-492B-974E-72501751452C' OR e.EnterpriseParentId = 'D8686AEA-5536-46B4-BDBA-76A059B99533');

INSERT INTO dbo.RoleGroupPropertyUserMapping
(
    Id,
    UserId,
    RoleGroupPropertyId,
    IsActive,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt
)
SELECT NEWID(),
       u.Id,
       rgp.Id,
       1,
       0,
       '00000000-0000-0000-0000-000000000000',
       @InsertedAt,
       '00000000-0000-0000-0000-000000000000',
       @InsertedAt
FROM dbo.MDEnterprise e
    JOIN dbo.MDLocation l
        ON e.Id = l.MDEnterpriseId
    JOIN dbo.MDRoleGroupProperty rgp
        ON rgp.RoleId = 'B1C444EE-5A6E-4C3E-863E-FB8C1D481776'
           AND rgp.MDEnterpriseId = e.Id
           AND rgp.MDLocationId = l.Id
    LEFT JOIN dbo.AspNetUsers u
        ON 1 = 1
WHERE u.Id IN ( 'B306FF81-4DC0-495D-A3BE-9457819972C4', 'D4BF4F9E-4EE4-49E3-986B-CAC51B9F7D2C',
                '28B3C9E7-76BC-4362-A156-6EDAA4D9D1CE'
              )
      AND NOT EXISTS
(
    SELECT *
    FROM dbo.RoleGroupPropertyUserMapping original
    WHERE original.UserId = u.Id
          AND original.RoleGroupPropertyId = rgp.Id
)
      AND (e.EnterpriseParentId = 'D895BDF3-EE27-4E7A-AC25-3976F73E0269' OR e.EnterpriseParentId = '493CCC70-9BA3-492B-974E-72501751452C' OR e.EnterpriseParentId = 'D8686AEA-5536-46B4-BDBA-76A059B99533');	  
	  

	  --SELECT u.UserName, r.Name, e.Name FROM dbo.RoleGroupPropertyUserMapping um
	  --JOIN dbo.MDRoleGroupProperty r ON um.RoleGroupPropertyId = r.Id
	  --JOIN dbo.AspNetUsers u ON um.UserId = u.Id 
	  --JOIN dbo.MDEnterprise e ON r.MDEnterpriseId = e.Id 
	  --JOIN dbo.AspNetRoles role ON role.Id = r.RoleId
	  --WHERE um.InsertedAt = '2019-08-27 18:01:44.293'
	  --ORDER BY u.UserName DESC
      
	  --DELETE dbo.RoleGroupPropertyUserMapping
	  --WHERE InsertedAt = '2019-08-27 18:01:44.293'

	  --SELECT r.RoleId, um.UserId, r.MDLocationId,um.InsertedAt,COUNT(*) FROM dbo.MDRoleGroupProperty r 
	  --JOIN dbo.RoleGroupPropertyUserMapping um 
	  --ON r.Id = um.RoleGroupPropertyId
	  --JOIN dbo.MDEnterprise e ON e.Id = r.MDEnterpriseId
	  --WHERE e.EnterpriseParentId = '22FD756E-9835-48B7-9405-EF8916D4AAD3'
	  --AND r.RoleId = 'B1C444EE-5A6E-4C3E-863E-FB8C1D481776'
	  --GROUP BY r.RoleId, um.UserId, r.MDLocationId, um.InsertedAt
	  --HAVING COUNT(*) > 1

	  --DELETE dbo.RoleGroupPropertyUserMapping
	  --WHERE Id IN ( SELECT MAX(um.Id) FROM dbo.MDRoleGroupProperty r 
	  --JOIN dbo.RoleGroupPropertyUserMapping um 
	  --ON r.Id = um.RoleGroupPropertyId
	  --JOIN dbo.MDEnterprise e ON e.Id = r.MDEnterpriseId
	  --WHERE e.EnterpriseParentId = '22FD756E-9835-48B7-9405-EF8916D4AAD3'
	  --AND r.RoleId = 'B1C444EE-5A6E-4C3E-863E-FB8C1D481776'
	  ----AND um.InsertedAt = '2019-08-27 18:18:52.063'
	  --AND um.IsActive = 1 AND r.IsActive  = 1
	  --GROUP BY r.RoleId, um.UserId, r.MDLocationId
	  --HAVING COUNT(*) > 1) 