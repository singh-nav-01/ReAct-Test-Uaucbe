--1
IF NOT EXISTS (SELECT * FROM dbo.MDEnterprise WHERE Name='GTCM')
BEGIN

DECLARE	@pOpuId UNIQUEIDENTIFIER, @pOpuParentId UNIQUEIDENTIFIER, @pTypeId UNIQUEIDENTIFIER

SET @pOpuId = NEWID()

SET @pOpuParentId = (SELECT TOP 1 Id 
								FROM MDEnterprise
								WHERE Name='Corporate Unit')

SET @pTypeId = (SELECT TOP 1 Id 
								FROM EnumerationItem
								WHERE Name='OPU' and EnumerationId in 
									(SELECT TOP 1 Id 
									FROM Enumeration
									WHERE Name='Enterprise Type'))

INSERT INTO MDEnterprise VALUES(@pOpuId,
'GTCM',
'GTCM',
0,
'Group Technical & Capability Management Corporate Office',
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

END
GO

--2
IF NOT EXISTS (SELECT * FROM dbo.MDEnterprise WHERE Name='PTVSSB')
BEGIN

DECLARE	@pOpuId UNIQUEIDENTIFIER, @pOpuParentId UNIQUEIDENTIFIER, @pTypeId UNIQUEIDENTIFIER

SET @pOpuId = NEWID()

SET @pOpuParentId = (SELECT TOP 1 Id 
								FROM MDEnterprise
								WHERE Name='Research & Technology')

SET @pTypeId = (SELECT TOP 1 Id 
								FROM EnumerationItem
								WHERE Name='OPU' and EnumerationId in 
									(SELECT TOP 1 Id 
									FROM Enumeration
									WHERE Name='Enterprise Type'))

INSERT INTO MDEnterprise VALUES(@pOpuId,
'PTVSSB',
'PTVSSB',
0,
'PTVSSB',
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

END
GO

--3.1
UPDATE MDEnterprise
SET AcronymName='P&CS', Description='Planning & Corporate Strategy'
WHERE Name='P&CS'
--3.2
UPDATE MDEnterprise
SET AcronymName='GTS', Description='Group Technical Solution Corporate Office'
WHERE Name='GTS'
--3.3
UPDATE MDEnterprise
SET AcronymName='HSSE',Name='HSSE', Description='Health Safety, Security & Environment'
WHERE Name='HSE'
--3.4
UPDATE MDEnterprise
SET AcronymName='GP', Description='Group Procurement Corporate Office'
WHERE Name='GP'
--3.5
UPDATE MDEnterprise
SET AcronymName='GTD', Description='Group Technical Data Corporate Office'
WHERE Name='GTD'
--3.6
UPDATE MDEnterprise
SET AcronymName='GR&T', Description='Group Research & Technology Corporate Office'
WHERE Name='GR&T'
--3.7
UPDATE MDEnterprise
SET AcronymName='Finance', Description='Finance'
WHERE Name='Finance'
--3.8
UPDATE MDEnterprise
SET AcronymName='SVP Office', Description='SVP Office'
WHERE Name='SVP Office'
--3.9
UPDATE MDEnterprise
SET AcronymName='Legal', Description='Legal'
WHERE Name='Legal'
--3.10
UPDATE MDEnterprise
SET AcronymName='HRM', Description='Human Resource Management'
WHERE Name='HRM'
--3.11
UPDATE MDEnterprise
SET AcronymName='GPD', Description='Group Project Delivery Corporate Office'
WHERE Name='GPD'

--4
UPDATE MDEnterprise
SET AcronymName='TO', Name = 'TO'
WHERE Name='Transformation Office'

UPDATE dbo.MDEnterprise
SET Name = 'Corporate Function'
WHERE Name = 'Corporate Unit'