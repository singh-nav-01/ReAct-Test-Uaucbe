UPDATE U
SET U.BuId = PEE.Id
FROM dbo.UAUCReport AS U
    JOIN dbo.MDEnterprise AS E
        ON U.MDEnterpriseId = E.Id
    JOIN dbo.MDEnterprise AS PE
        ON PE.Id = E.EnterpriseParentId
    JOIN dbo.MDEnterprise AS PEE
        ON PEE.Id = PE.EnterpriseParentId
    JOIN dbo.EnumerationItem T
        ON PEE.EnterpriseTypeId = T.Id
WHERE T.Name = 'Business Unit'
      AND U.BuId IS NULL;


UPDATE U
SET U.BuId = PEEE.Id
FROM dbo.UAUCReport AS U
    JOIN dbo.MDEnterprise AS E
        ON U.MDEnterpriseId = E.Id
    JOIN dbo.MDEnterprise AS PE
        ON PE.Id = E.EnterpriseParentId
    JOIN dbo.MDEnterprise AS PEE
        ON PEE.Id = PE.EnterpriseParentId
    JOIN dbo.MDEnterprise AS PEEE
        ON PEEE.Id = PEE.EnterpriseParentId
    JOIN dbo.EnumerationItem T
        ON PEEE.EnterpriseTypeId = T.Id
WHERE T.Name = 'Business Unit'
      AND U.BuId IS NULL;