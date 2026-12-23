IF NOT EXISTS (SELECT * FROM dbo.MDEnterprise WHERE Name='Exploration') AND 
       EXISTS (SELECT * FROM dbo.MDEnterprise WHERE Name='Upstream')
BEGIN

DECLARE	@pOpuId UNIQUEIDENTIFIER, @pOpuParentId UNIQUEIDENTIFIER, @pTypeId UNIQUEIDENTIFIER

SET @pOpuId = NEWID()

SET @pOpuParentId = (SELECT TOP 1 Id 
								FROM MDEnterprise
								WHERE Name='Upstream')

SET @pTypeId = (SELECT TOP 1 Id 
								FROM EnumerationItem
								WHERE Name='OPU' and EnumerationId in 
									(SELECT TOP 1 Id 
									FROM Enumeration
									WHERE Name='Enterprise Type'))

INSERT INTO MDEnterprise VALUES(@pOpuId,
'Exploration',
NULL,
0,
'Exploration',
'',
@pOpuParentId,
@pTypeId,
NUll,
0,
0,
1,
0,
'00000000-0000-0000-0000-000000000000',
GETDATE(),
'00000000-0000-0000-0000-000000000000',
GETDATE(),
'00000000-0000-0000-0000-000000000000',
NUll)

UPDATE MDEnterprise 
SET EnterpriseParentId = @pOpuId
WHERE Name='Exploration Malaysia'

END
GO

IF NOT EXISTS (SELECT * FROM dbo.MDEnterprise WHERE Name='Wells') AND 
       EXISTS (SELECT * FROM dbo.MDEnterprise WHERE Name='Upstream')
BEGIN

DECLARE	@pOpuId UNIQUEIDENTIFIER, @pOpuParentId UNIQUEIDENTIFIER, @pTypeId UNIQUEIDENTIFIER

SET @pOpuId = NEWID()

SET @pOpuParentId = (SELECT TOP 1 Id 
								FROM MDEnterprise
								WHERE Name='Upstream')

SET @pTypeId = (SELECT TOP 1 Id 
								FROM EnumerationItem
								WHERE Name='OPU' and EnumerationId in 
									(SELECT TOP 1 Id 
									FROM Enumeration
									WHERE Name='Enterprise Type'))

INSERT INTO MDEnterprise VALUES(@pOpuId,
'Wells',
NULL,
0,
'Wells',
'',
@pOpuParentId,
@pTypeId,
NUll,
0,
0,
1,
0,
'00000000-0000-0000-0000-000000000000',
GETDATE(),
'00000000-0000-0000-0000-000000000000',
GETDATE(),
'00000000-0000-0000-0000-000000000000',
NUll)

UPDATE MDEnterprise 
SET EnterpriseParentId = @pOpuId
WHERE Name='Wells Malaysia'

END
GO