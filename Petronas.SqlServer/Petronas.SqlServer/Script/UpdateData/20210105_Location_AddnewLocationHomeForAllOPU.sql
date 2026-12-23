declare @IDParentLocationList table (ID UNIQUEIDENTIFIER )

insert into @IDParentLocationList
SELECT ID
FROM MDLocation
WHERE LocationParentId is null

declare @idparentlocation UNIQUEIDENTIFIER
select @idparentlocation = min(ID) from @IDParentLocationList
while @idparentlocation is not null
begin
  declare @idmdEnterprise UNIQUEIDENTIFIER
  set @idmdEnterprise = (select MDEnterpriseId from MDLocation where id = @idparentlocation)
  If not exists (select * from MDLocation where MDEnterpriseId = @idmdEnterprise and Name = 'Home')
  begin
  If not exists (select * from MDEnterprise Where Id = @idmdEnterprise and EnterpriseTypeId != 'CAFE87FB-D44E-47BA-AA3A-18E12B5E37A9')
	begin
	Insert into MDLocation
	(
	   [Id]
      ,[Name]
      ,[AcronymName]
      ,[Description]
      ,[Order]
      ,[IsOnShore]
      ,[IsPerformanceReportRequired]
      ,[IntegratedLocationId]
      ,[LocationParentId]
      ,[MDEnterpriseId]
      ,[IsActive]
      ,[IsDeleted]
      ,[InsertedById]
      ,[InsertedAt]
      ,[UpdatedById]
      ,[UpdatedAt]
      ,[LocationTypeId]
      ,[IsHideForUAUC]
      ,[ColorCode]
      ,[EmailTenantCare]
      ,[MDEnterprisePdtId]
      ,[IsProcessArea]
      ,[StartDate]
      ,[EndDate]
	)
	Values
	(
		NEWID(),
		'Home',
		'',
		'Home',
		'3',
		'1',
		null,
		null,
		@idparentlocation,
		@idmdEnterprise,
		'1',
		'0',
		'00000000-0000-0000-0000-000000000000',
		GETDATE(),
		'00000000-0000-0000-0000-000000000000',
		GETDATE(),
		'181EDE37-073A-46EC-99DB-B5C7E21116CF',
		'0',
		null,
		'',
		null,
		'1',
		null,
		null
	)
	end
  end

  select @idparentlocation = min(ID) from @IDParentLocationList where ID > @idparentlocation
end
