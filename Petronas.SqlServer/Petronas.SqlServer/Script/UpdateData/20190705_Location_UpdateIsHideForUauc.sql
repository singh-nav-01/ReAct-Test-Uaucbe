/*
Run this script on:

ptsg-1uaucdb01.database.windows.net.HSSE_UAUC    -  This database will be modified

to synchronize it with:

..UAUC_Prod_20190704

You are recommended to back up your database before running this script

Script created by SQL Data Compare version 13.3.5.6244 from Red Gate Software Ltd at 7/5/2019 11:30:55 AM

*/
		
SET NUMERIC_ROUNDABORT OFF
GO
SET ANSI_PADDING, ANSI_WARNINGS, CONCAT_NULL_YIELDS_NULL, ARITHABORT, QUOTED_IDENTIFIER, ANSI_NULLS, NOCOUNT ON
GO
SET DATEFORMAT YMD
GO
SET XACT_ABORT ON
GO
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE
GO
BEGIN TRANSACTION

PRINT(N'Drop constraints from [dbo].[MDLocation]')
ALTER TABLE [dbo].[MDLocation] NOCHECK CONSTRAINT [FK_dbo.MDLocation_dbo.AspNetUsers_InsertedById]
ALTER TABLE [dbo].[MDLocation] NOCHECK CONSTRAINT [FK_dbo.MDLocation_dbo.AspNetUsers_UpdatedById]
ALTER TABLE [dbo].[MDLocation] NOCHECK CONSTRAINT [FK_dbo.MDLocation_dbo.MDEnterprise_MDEnterpriseId]
ALTER TABLE [dbo].[MDLocation] NOCHECK CONSTRAINT [FK_dbo.MDLocation_dbo.MDLocation_LocationParentId]
ALTER TABLE [dbo].[MDLocation] NOCHECK CONSTRAINT [FK_dbo.MDLocation_dbo.MDLocationType_LocationTypeId]

PRINT(N'Update rows in [dbo].[MDLocation]')
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = 'cf667240-dfe5-4aa5-a998-01d667b0744a'
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = '6c806d2d-2448-46f7-88cc-0b08d8804c16'
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = '9b0bdac4-96c0-4d7a-aa98-1634c2954b5f'
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = 'cf626972-066f-467c-a0e5-1b9749a7191d'
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = 'b5a60b5f-fcf3-4ac1-90c4-2b09d67e390d'
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = '5ee6b4fb-3c57-4d52-bf8e-2efeed8ce1ef'
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = '5f3de822-f7b0-4dbf-800b-39133e8a7e58'
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = 'b215c576-c790-40c8-a521-4cb184157ccf'
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = '235f0dc7-a61e-4ef9-a7d9-503cc1dd7ec4'
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = '1adb7f8d-b6d8-4568-8fd4-53abaf2a2f8b'
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = '6cd52c7f-3875-4d81-8890-55af117981ca'
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = 'd1a999b8-559a-499a-ad90-618786fe2e61'
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = 'a5289f1c-7374-4231-aae2-67df96369676'
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = 'a60d200e-eaa1-4717-a020-761b67230e55'
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = '37e20484-1cd3-438a-8a92-782b6da232c2'
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = '36d82e5c-33b8-40ee-9d35-7c419566e539'
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = '55d8ac29-1608-4423-b89d-86f4d8a9834a'
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = '25cc4dd3-d146-451d-a534-a202c3cdf4e1'
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = '5c1f0d71-d1d2-49f5-b229-a49e010de6e3'
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = '43191ab0-73d4-47de-a584-ab762b530f79'
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = 'b0ccd708-d9bb-4000-917a-aefeb2f3de0a'
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = '67b18f20-9cde-42aa-9d0a-bc01d9240ee4'
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = '83978b99-faef-4939-82af-c0eff541c861'
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = '551202ef-667b-4d2c-84dc-c555d79b6d0e'
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = '33e88597-adde-4864-9892-c929a0a809d9'
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = '59813341-10fd-419a-b89a-db8203f2be33'
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = 'dbcbe8f2-38d6-42a8-89bd-e7aa7fb1313a'
UPDATE [dbo].[MDLocation] SET [IsActive]=0 WHERE [Id] = 'ce7de418-5b23-4844-8105-e8be68d76bb2'
PRINT(N'Operation applied to 28 rows out of 28')

PRINT(N'Add constraints to [dbo].[MDLocation]')
ALTER TABLE [dbo].[MDLocation] CHECK CONSTRAINT [FK_dbo.MDLocation_dbo.AspNetUsers_InsertedById]
ALTER TABLE [dbo].[MDLocation] CHECK CONSTRAINT [FK_dbo.MDLocation_dbo.AspNetUsers_UpdatedById]
ALTER TABLE [dbo].[MDLocation] CHECK CONSTRAINT [FK_dbo.MDLocation_dbo.MDEnterprise_MDEnterpriseId]
ALTER TABLE [dbo].[MDLocation] CHECK CONSTRAINT [FK_dbo.MDLocation_dbo.MDLocation_LocationParentId]
ALTER TABLE [dbo].[MDLocation] CHECK CONSTRAINT [FK_dbo.MDLocation_dbo.MDLocationType_LocationTypeId]
COMMIT TRANSACTION
GO
