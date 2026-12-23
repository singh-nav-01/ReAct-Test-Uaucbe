DROP table #Thien_UserRoleProperty

--### Prepare data
SELECT  '00000000-0000-0000-0000-000000000000' AS UaucUserId ,
        u.Emails ,
        r.Name AS HseRoleName ,
        r.DisplayName AS HseRoleDisplayName ,
        ( RIGHT(r.Name, LEN(r.Name) - CHARINDEX('_', r.Name)) ) AS HseRoleRoleNameWithoutTenant ,
        '            ' AS TenantName ,
        '00000000-0000-0000-0000-000000000000' AS UaucRoleId ,
        '00000000-0000-0000-0000-000000000000' AS UaucMdEnterpriseId ,
        r.TenantId AS HseTenantId ,
        '                                                            ' AS UaucOpuName
INTO    #Thien_UserRoleProperty
FROM    IP_Products_HSEOnline_Profile_Production.dbo.[User] u
        INNER JOIN IP_Products_HSEOnline_Profile_Production.dbo.UserInRoles ur ON ur.UserId = u.Id
        INNER JOIN IP_Products_HSEOnline_Profile_Production.dbo.Role r ON r.Id = ur.RoleId
WHERE   u.IsDeleted = 0
        AND ur.IsDeleted = 0
        AND r.IsDeleted = 0
        AND r.DisplayName IN ( SELECT   Name
                               FROM     dbo.AspNetRoles );


--### Update lacking columns
UPDATE  urp
SET     urp.TenantName = t.Name
FROM    #Thien_UserRoleProperty urp
        INNER JOIN IP_Products_HSEOnline_Backoffice_Production.dbo.Tenant t ON t.Id = urp.HseTenantId;


UPDATE  urp
SET     urp.UaucRoleId = r.Id
FROM    #Thien_UserRoleProperty urp
        INNER JOIN dbo.AspNetRoles r ON r.Name = urp.HseRoleDisplayName;


UPDATE  urp
SET     urp.UaucMdEnterpriseId = e.Id ,
        urp.UaucOpuName = e.Name
FROM    #Thien_UserRoleProperty urp
        INNER JOIN dbo.MDEnterprise e ON e.UhseTenantId = urp.HseTenantId;

UPDATE  urp
SET     urp.UaucUserId = u.Id
FROM    #Thien_UserRoleProperty urp
        INNER JOIN dbo.AspNetUsers u ON u.Email = urp.Emails;


--### Insert into MDRoleGroupProperty
INSERT  INTO dbo.MDRoleGroupProperty
        ( Id ,
          Name ,
          Description ,
          RoleId ,
          MDEnterpriseId ,
          MDLocationId ,
          IsActive ,
          IsDeleted ,
          InsertedById ,
          InsertedAt ,
          UpdatedById ,
          UpdatedAt
		 )
        SELECT  NEWID() , -- Id - uniqueidentifier
                TenantName + '_' + HseRoleDisplayName AS Name , -- Name - nvarchar(max)
                'Group Properties of ' + HseRoleDisplayName AS [Description] , -- Description - nvarchar(max)
                UaucRoleId , -- RoleId - uniqueidentifier
                UaucMdEnterpriseId , -- MDEnterpriseId - uniqueidentifier
                NULL , -- MDLocationId - uniqueidentifier
                1 , -- IsActive - bit
                0 , -- IsDeleted - bit
                '00000000-0000-0000-0000-000000000000' , -- InsertedById - uniqueidentifier
                GETDATE() , -- InsertedAt - datetime
                '00000000-0000-0000-0000-000000000000' , -- UpdatedById - uniqueidentifier
                GETDATE()  -- UpdatedAt - datetime
        FROM    ( SELECT DISTINCT
                            HseRoleDisplayName ,
                            UaucRoleId ,
                            UaucMdEnterpriseId ,
                            TenantName
                  FROM      #Thien_UserRoleProperty
                ) t
                LEFT JOIN dbo.MDRoleGroupProperty t2 ON t.UaucRoleId = t2.RoleId
                                                        AND t.UaucMdEnterpriseId = t2.MDEnterpriseId
                                                        AND t2.MDLocationId IS NULL
        WHERE   t2.Id IS NULL
                AND t.UaucMdEnterpriseId <> '00000000-0000-0000-0000-000000000000';





--### Insert into RoleGroupPropertyUserMapping
INSERT  INTO dbo.RoleGroupPropertyUserMapping
        ( Id ,
          UserId ,
          RoleGroupPropertyId ,
          IsActive ,
          IsDeleted ,
          InsertedById ,
          InsertedAt ,
          UpdatedById ,
          UpdatedAt
												
        )
        SELECT  NEWID() , -- Id - uniqueidentifier
                t.UaucUserId , -- UserId - uniqueidentifier
                t2.Id , -- RoleGroupPropertyId - uniqueidentifier
                1 , -- IsActive - bit
                0 , -- IsDeleted - bit
                '00000000-0000-0000-0000-000000000000' , -- InsertedById - uniqueidentifier
                GETDATE() , -- InsertedAt - datetime
                '00000000-0000-0000-0000-000000000000' , -- UpdatedById - uniqueidentifier
                GETDATE()  -- UpdatedAt - datetime
        FROM    #Thien_UserRoleProperty t
                INNER JOIN dbo.MDRoleGroupProperty t2 ON t.UaucMdEnterpriseId = t2.MDEnterpriseId
                                                         AND t.UaucRoleId = t2.RoleId
                                                         AND t2.MDLocationId IS NULL
                LEFT JOIN dbo.RoleGroupPropertyUserMapping t3 ON t.UaucUserId = t3.UserId
                                                              AND t2.Id = t3.RoleGroupPropertyId
        WHERE   t3.Id IS NULL
                AND t.UaucUserId <> '00000000-0000-0000-0000-000000000000';

				
--###Testing script

SELECT  *
FROM    dbo.AspNetRoles;


SELECT  *
FROM    dbo.MDEnterprise;


SELECT  *
FROM    dbo.MDRoleGroupProperty;

SELECT  *
FROM    dbo.RoleGroupPropertyUserMapping;
		
--SELECT 
--        --Emails ,
--        --HseRoleName ,
--        --HseRoleDisplayName ,
--        --HseRoleRoleNameWithoutTenant ,
--        --TenantName ,
--        TenantName + '_' + HseRoleDisplayName AS Name ,
--        'Group Properties of ' + HseRoleDisplayName AS [Description] ,
--        UaucRoleId ,
--        UaucMdEnterpriseId ,
--        NULL AS MdLocationId ,
--        1 AS IsActive
--        --HseTenantId
--FROM    ( SELECT DISTINCT
--                    HseRoleDisplayName ,
--                    UaucRoleId ,
--                    UaucMdEnterpriseId ,
--                    TenantName
--          FROM      #Thien_UserRoleProperty
--        ) t
--        LEFT JOIN dbo.MDRoleGroupProperty t2 ON t.UaucRoleId = t2.RoleId
--                                                AND t.UaucMdEnterpriseId = t2.MDEnterpriseId
--                                                AND t2.MDLocationId IS NULL
--WHERE   t2.Id IS NULL
--        AND t.UaucMdEnterpriseId <> '00000000-0000-0000-0000-000000000000';


--SELECT TOP 100
--        t.UaucUserId ,
--        t2.Id AS RoleGroupPropertyId
--FROM    #Thien_UserRoleProperty t
--        INNER JOIN dbo.MDRoleGroupProperty t2 ON t.UaucMdEnterpriseId = t2.MDEnterpriseId
--                                                 AND t.UaucRoleId = t2.RoleId
--                                                 AND t2.MDLocationId IS NULL;

SELECT TOP 100
        *
FROM    #Thien_UserRoleProperty;

