IF EXISTS (SELECT * FROM AspNetRoles WHERE Name = 'UAUC HSE Manager')
BEGIN
    DELETE FROM [AspNetUserRoles]
    WHERE RoleId IN
          (
              SELECT Id FROM AspNetRoles WHERE Name = 'UAUC Due Date Extension Approver'
          );

    DELETE FROM RoleAccessRightMapping
    WHERE RoleId IN
          (
              SELECT Id FROM AspNetRoles WHERE Name = 'UAUC Due Date Extension Approver'
          );

    DELETE FROM MDRoleGroupProperty
    WHERE RoleId IN
          (
              SELECT Id FROM AspNetRoles WHERE Name = 'UAUC Due Date Extension Approver'
          );

    DELETE FROM RoleGroupPropertyUserMapping
    WHERE RoleGroupPropertyId IN
          (
              SELECT Id
              FROM MDRoleGroupProperty
              WHERE RoleId IN
                    (
                        SELECT Id FROM AspNetRoles WHERE Name = 'UAUC Due Date Extension Approver'
                    )
          );

    DELETE FROM AspNetRoles
    WHERE Name = 'UAUC Due Date Extension Approver';
END;
GO

----
UPDATE AspNetRoles
SET Name = 'UAUC Due Date Extension Approver',
    Description = 'UAUC Due Date Extension Approver'
WHERE Name = 'UAUC HSE Manager';
GO