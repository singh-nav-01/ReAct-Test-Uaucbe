DECLARE @EnterpriseTypeId UNIQUEIDENTIFIER
SET @EnterpriseTypeId = (SELECT TOP 1 Id FROM EnumerationItem WHERE Name = 'Sub Business Unit')
UPDATE dbo.MDEnterprise 
SET EnterpriseTypeId = @EnterpriseTypeId
where EnterpriseTypeId <> (select Id from dbo.EnumerationItem where Name = 'Business Unit') 
and Id in (select Distinct(EnterpriseParentId) from dbo.MDEnterprise where EnterpriseParentId is not null) 
and EnterpriseParentId is not null