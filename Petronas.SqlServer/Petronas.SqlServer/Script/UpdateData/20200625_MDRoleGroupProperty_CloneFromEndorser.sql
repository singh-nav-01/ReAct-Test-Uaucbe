DECLARE @RoleEndorserId UNIQUEIDENTIFIER;
DECLARE @RoleResumptionId UNIQUEIDENTIFIER;

SELECT @RoleEndorserId = Id
FROM dbo.AspNetRoles
WHERE Name LIKE '%Endorser%';

SELECT @RoleResumptionId = Id
FROM dbo.AspNetRoles
WHERE Name LIKE '%Resumption Authority%';


--MDRoleGroupProperty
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
       e.Name + '_' + l.Name + '_' + 'UAUC Resumption Authority',
       e.Name + '_' + l.Name + '_' + 'UAUC Resumption Authority',
       @RoleResumptionId,
       r.MDEnterpriseId,
       r.MDLocationId,
       1,
       0,
       '00000000-0000-0000-0000-000000000000',
       GETDATE(),
       '00000000-0000-0000-0000-000000000000',
       GETDATE()
FROM dbo.MDRoleGroupProperty r
    JOIN dbo.MDLocation l
        ON r.MDLocationId = l.Id
    JOIN dbo.MDEnterprise e
        ON e.Id = r.MDEnterpriseId
WHERE r.RoleId = @RoleEndorserId
      AND r.IsActive = 1
      AND r.IsDeleted = 0
GROUP BY r.MDEnterpriseId,
         r.MDLocationId,
		 e.Name,
		 l.Name;


--AspNetUserRoles
INSERT INTO dbo.AspNetUserRoles
(
    UserId,
    RoleId
)
SELECT 
       u.UserId,
       @RoleResumptionId
FROM dbo.RoleGroupPropertyUserMapping u
    JOIN dbo.MDRoleGroupProperty r
        ON u.RoleGroupPropertyId = r.Id
    JOIN dbo.MDRoleGroupProperty r2
        ON r.MDLocationId = r2.MDLocationId
           AND r.MDEnterpriseId = r2.MDEnterpriseId
WHERE u.IsDeleted = 0
      AND u.IsActive = 1
      AND r.IsDeleted = 0
      AND r.IsActive = 1
      AND r.RoleId = @RoleEndorserId
      AND r2.RoleId = @RoleResumptionId


--RoleGroupPropertyUserMapping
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
       u.UserId,
       r2.Id,
       1,
       0,
       '00000000-0000-0000-0000-000000000000',
       GETDATE(),
       '00000000-0000-0000-0000-000000000000',
       GETDATE()
FROM dbo.RoleGroupPropertyUserMapping u
    JOIN dbo.MDRoleGroupProperty r
        ON u.RoleGroupPropertyId = r.Id
    JOIN dbo.MDRoleGroupProperty r2
        ON r.MDLocationId = r2.MDLocationId
           AND r.MDEnterpriseId = r2.MDEnterpriseId
WHERE u.IsDeleted = 0
      AND u.IsActive = 1
      AND r.IsDeleted = 0
      AND r.IsActive = 1
      AND r.RoleId = @RoleEndorserId
      AND r2.RoleId = @RoleResumptionId
GROUP BY u.UserId,
         r2.Id;
