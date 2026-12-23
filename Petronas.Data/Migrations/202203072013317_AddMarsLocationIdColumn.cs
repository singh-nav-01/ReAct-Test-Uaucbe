namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddMarsLocationIdColumn : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MDLocation", "MarsLocationId", c => c.Guid());

            Sql(@"/*
Run this script on:

..UAUC_Location    -  This database will be modified

to synchronize it with:

..20211119_UAUC

You are recommended to back up your database before running this script

Script created by SQL Data Compare version 14.5.1.18536 from Red Gate Software Ltd at 8/3/2022 4:17:37 AM

*/
		
SET NUMERIC_ROUNDABORT OFF
GO
SET ANSI_PADDING, ANSI_WARNINGS, CONCAT_NULL_YIELDS_NULL, ARITHABORT, QUOTED_IDENTIFIER, ANSI_NULLS, NOCOUNT ON
GO
SET DATEFORMAT YMD
GO
SET XACT_ABORT ON
GO
SET TRANSACTION ISOLATION LEVEL Serializable
GO
BEGIN TRANSACTION

PRINT(N'Drop constraints from [dbo].[MDLocation]')
ALTER TABLE [dbo].[MDLocation] NOCHECK CONSTRAINT [FK_dbo.MDLocation_dbo.MDLocation_LocationParentId]

PRINT(N'Update rows in [dbo].[MDLocation]')
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='5c1d8180-cf4e-4c77-a6fc-0bc865db35a6' WHERE [Id] = '42a0a5dc-6394-4a6d-9a48-0295cd9896e4'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='259c04d3-4d3b-44bc-92e5-512270482a9b' WHERE [Id] = 'f493668a-92af-4bbf-b092-06b6ee0be4bf'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='f6595fc4-2bc0-4ea4-9af4-2014950d4850' WHERE [Id] = 'e06146d4-a0e1-4fd7-b5f9-0830404d912d'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='33fcd797-889d-46fc-995e-0adb2a17e891' WHERE [Id] = 'e8f2ef64-0412-4f15-b62d-087197819508'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='8d8c4b79-67a6-4dd4-9673-b6333f85dc60' WHERE [Id] = '4ae0dd98-24b7-4389-bba3-09152204078f'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='38a3d280-97ef-4f5e-abb1-6b3abd743219' WHERE [Id] = '900c992c-8c2b-49d2-b618-0c3fd4459829'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='6087bbd4-2196-429e-8e72-701b7c7c29af' WHERE [Id] = '39656cf7-6253-491c-9bf3-0d5e72909b34'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='3177a76a-0f6d-4860-b92b-d0974a7a1406' WHERE [Id] = '78de252b-0d9d-44b9-a7f4-0e89712e0405'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='d77a7e40-3086-4d46-8a29-b8d4901bec69' WHERE [Id] = '58884d32-1ef1-42bd-a704-1017302e4d0c'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='246b83b0-33ad-41fa-8e70-2d9f3a914147' WHERE [Id] = 'b0f0115a-d377-4845-8ecb-10b0d60dd53d'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='e2c84eb9-8ef3-4c8f-ab8e-c3d4a0f23e99' WHERE [Id] = 'b788c979-bed5-4ae2-b8f7-10c333ef08fd'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='c2828f6e-4c3c-4478-8b23-ef34fb5ef755' WHERE [Id] = 'f699f9fd-7a00-4e47-8a11-10fb37ee7a54'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='db2aad7c-0232-4906-ad25-26e9dd143e1a' WHERE [Id] = 'b9d8f701-b579-4281-a5ff-11e3efd8b8ac'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='e9c2bf95-84c1-4bb2-8636-753dab9db56c' WHERE [Id] = '3afd6d7b-eb85-4e01-8f1f-11f29af1f75b'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='083d826b-8d03-4844-9d69-a20e9a4dc997' WHERE [Id] = '1061392c-8231-4bdd-bff8-120ae5f8e12e'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='442d0fc7-441d-4efb-a5aa-920ff9a4ef1a' WHERE [Id] = '57b72b40-c4b5-4083-86a2-12604bb85c1f'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='f663830b-f1a8-41bc-96f9-e6a1bd865527' WHERE [Id] = '77305b89-6ccf-4b93-8687-13ed03c4724c'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='bdbd0fca-2844-40ba-9b0c-1cae51f825f1' WHERE [Id] = 'ca1ab3ca-2faa-44d8-b432-14478e14f2e7'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='52a6d675-41a9-4c39-889e-52841204ffba' WHERE [Id] = '01e3dfbe-f41b-4ecd-9f3f-14ea6de8aacb'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='4d189165-fe13-46fd-88b5-600638faa653' WHERE [Id] = 'c5bf2e1f-2abd-47b0-9f3a-1549501ad919'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='1c6e8fff-178c-4d0c-8e72-3da27fe1aff9' WHERE [Id] = '72581678-3c73-4f36-b10a-16aa31f0db15'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='a1e17305-a6ff-4e76-9002-67895d125dc4' WHERE [Id] = '07aeb88d-577d-4cb8-bca7-184d40cd0673'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='00a98b65-4f97-4060-8d5b-5d9cbe12279d' WHERE [Id] = '2b41da42-d0fa-494a-846e-1a3215cc3f02'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='df8bc20b-721a-4d94-9ff2-f0f47ae6b1bf' WHERE [Id] = '90000380-0349-45c2-92ac-1b776ec2d27a'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='59cbcfa0-4892-4052-9b96-6842cbb7fdb6' WHERE [Id] = 'd2b55cc8-1f4a-473f-b1b8-1e5d93bfaf2c'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='0e51515c-e034-474e-8e35-bf2fcea02db5' WHERE [Id] = '57f58de6-fb78-41e7-9659-2037b0e25ffa'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='4b43e4d5-c633-42e0-9d9b-9134ea67c2cf' WHERE [Id] = '05b56558-14b2-47b8-83da-210f196be954'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='6bf5ab11-57f9-44bc-806b-a21f2b940b51' WHERE [Id] = 'dd69e524-38c2-4d35-9b30-212ec36729ec'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='52a6d675-41a9-4c39-889e-52841204ffba' WHERE [Id] = '938208d7-bc49-4376-b3d5-2278ca876607'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='b2812b67-b6a7-482f-93e0-ec6c69fbd608' WHERE [Id] = '656a8d20-39e5-4e75-b3fc-232fe589d66f'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='6acb5855-80b4-403d-b044-af68efa58029' WHERE [Id] = '8901fa34-bf05-467e-8991-2414d5cb1059'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='904918e3-0edb-449a-9e41-2ae47bfc5faf' WHERE [Id] = '0b27a3ef-962c-40c6-90d7-28537c4bf3b8'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='6d467d9d-be34-4e0e-83c5-b20cd536714a' WHERE [Id] = '48ae69f3-b355-4c15-92bf-2901c925fdcc'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='b9a9f7db-979e-47e4-a43e-e80e88bdb636' WHERE [Id] = '6f0f4cd6-8bac-4f05-b220-2a63632cbd41'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='0794f6c2-3598-4320-abd6-1d925274b74e' WHERE [Id] = 'b670e626-35a2-4b53-bf92-2ab2645499b2'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='4b43e4d5-c633-42e0-9d9b-9134ea67c2cf' WHERE [Id] = '7b8e0fa0-a51d-4802-862c-2f0135504082'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='3665efd0-e1fd-41cc-9fb5-7b266f7e73bf' WHERE [Id] = '6ed007aa-6b18-424b-91de-2fc186611054'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='ee24e900-4bdf-4798-814f-ebbdaf98d4a9' WHERE [Id] = 'e0c05f74-d395-4908-b072-2ff02ca51367'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='ce9687ef-5b8d-46a9-b02b-4aeb0303c1ac' WHERE [Id] = 'f2526d7a-6aac-4563-8ea2-306e7ae62ca3'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='a83bafe1-5a93-4b65-9e64-6ce92f4424b6' WHERE [Id] = '11f1d123-b758-4de2-9d8d-34426d3f2403'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='e18b6865-dd2c-40f8-b79e-4248174ad338' WHERE [Id] = '61710a65-57a5-4f11-92cc-3632c69aca4f'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='1fa4d431-f974-46b8-abbf-cff8ff421372' WHERE [Id] = '3e66a584-6bf1-44bc-a3fe-3d0ce2feb8f8'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='3c8cdac9-dc5a-474f-8ab3-a750e767103d' WHERE [Id] = 'eee51eb8-94a0-4831-8b0e-3f6ec7ca69e6'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='73a43bbf-52a4-405f-9709-0ef5ec7db09b' WHERE [Id] = '2188ca5e-8075-424a-8fb9-3fbb181add05'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='b9a9f7db-979e-47e4-a43e-e80e88bdb636' WHERE [Id] = 'dd763a90-f53d-4f29-bfb6-405cef829302'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='8bed38ba-063c-49ee-bdec-dccba707ee54' WHERE [Id] = '62b2fdbf-576a-4e54-91ba-406cbeff964f'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='1c08fa95-75a8-41fd-a0e3-ac73c61de5b0' WHERE [Id] = 'eb0433b7-8514-4882-9d53-40b143517b33'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='2234cffa-273f-4483-acdf-66391a75b23f' WHERE [Id] = '1e604ddb-e621-4760-adf2-4168e3a178c5'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='c29c6845-f3cf-4f11-9df3-139a976b6e0f' WHERE [Id] = '208a9e9e-ed13-47e9-b880-41ab18346d71'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='a376381d-e170-4a92-b8e1-220f69322944' WHERE [Id] = 'a9c16c5c-837e-46e7-a464-428d9fd52ecf'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='6d0c7ba4-bd80-4e8d-b1d9-6b4e9032aec3' WHERE [Id] = '20e23d29-8e9f-4112-b325-42f89453c97d'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='20918f58-f88f-4aef-ad3c-70503854e637' WHERE [Id] = '774295ae-7d28-47c0-a27b-4407c846bc36'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='edd348f8-501d-4b13-92d8-cd83adffde5c' WHERE [Id] = '954a1a88-7a4c-41f4-aae3-4539cef57b16'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='52a6d675-41a9-4c39-889e-52841204ffba' WHERE [Id] = '21bca79c-997e-415d-a5b0-4582a5e64b0d'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='ee431608-d34f-4e02-9436-199d7f29ae29' WHERE [Id] = '0613dd7a-b6b9-4eaf-8edb-47005aa2cae6'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='309371d8-b538-4d3e-a384-2060427cc11a' WHERE [Id] = 'bb574dc3-b400-400a-8a0b-4757954be1bf'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='b9a9f7db-979e-47e4-a43e-e80e88bdb636' WHERE [Id] = 'b4b9bb35-0409-4a96-8c22-4820b2dcd9b8'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='1114366c-9a1e-47d2-a27d-f06e02f3f887' WHERE [Id] = '57451093-1704-4015-9d05-4cd110714a2d'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='601ba552-b437-48bc-b178-11b0d6e5ee29' WHERE [Id] = '227d96a9-9b4e-4d43-aa86-4f65060c56f4'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='1c6e8fff-178c-4d0c-8e72-3da27fe1aff9' WHERE [Id] = 'b26885e5-7f94-4e13-a3a0-5069d3e22ab9'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='ab9f8517-896f-4798-85d6-7889b871ccf5' WHERE [Id] = 'e15796bd-1307-4f07-9e65-50baacbf3697'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='735dd6e9-6ae1-4353-a8f5-6a62a5c5141b' WHERE [Id] = '1ea279d0-d5b3-4941-aa1f-53c753537a0f'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='2c2693b5-960b-485e-bf19-c30cffd41b13' WHERE [Id] = '27f70698-0dc5-4433-81ee-540095efc6d4'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='caf6aeba-57d4-4a4c-b546-7f8964f03448' WHERE [Id] = '562d48ef-8f47-47c9-ab9b-55b5c0a54374'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='b7fdb218-0c6c-42fe-a273-f30f51a3fc43' WHERE [Id] = '8a5caea4-0bb2-4135-90e7-5764972f30af'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='535ebcc8-d76a-4466-ad69-cc826e4b30f5' WHERE [Id] = '21f2ed2b-eef6-4378-9f21-587c773000a2'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='560ccacd-f4ba-4e48-88f3-f30d3fc9787f' WHERE [Id] = '5cc78310-9db6-4811-ad32-5acab6abbcff'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='a09f4045-30ba-4519-8adc-1e2c1a7c3c0f' WHERE [Id] = '73fa80e9-807d-408b-b6a9-5b98f1332876'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='b9a9f7db-979e-47e4-a43e-e80e88bdb636' WHERE [Id] = '87160344-af5e-4445-a4e9-61223133908c'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='030c6c14-8d96-4ea1-9cde-49ee94d95d50' WHERE [Id] = '8e35df7a-10e0-46c4-83fb-61cd362e4af5'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='ac0bf136-2c44-4256-a05c-f35649fd4777' WHERE [Id] = '1eb5e5b8-fe9c-4dba-bf4c-6581a585aeb6'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='80b1d76c-1891-4694-a9b0-5fc4db11d757' WHERE [Id] = 'af600707-d523-401c-9bcc-65f342d9ea76'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='022f2773-b60a-45be-9821-5303e476aad9' WHERE [Id] = '9bea9fa5-288c-4441-b9bb-67ac7a2191c7'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='f6bd75ba-6c86-48bc-a44c-8ed692158f0c' WHERE [Id] = '1ddaf50e-0521-4dcc-b3b3-6971935e2b0d'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='cfa8849c-3672-4f23-9313-b9ed45229068' WHERE [Id] = 'b8fcdd0a-6502-421b-b556-6b7e85e264c4'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='5431a47a-b31f-4c08-94d4-ad473a3d1b75' WHERE [Id] = 'a8bdf5fa-836f-40c4-95e6-6d553376411f'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='c2055a35-f6df-4a28-af24-a5a981605f2b' WHERE [Id] = '55a90416-5564-4a8b-9b16-6deec0f68dfb'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='e7d606da-882d-4c8a-a000-a35329ee1104' WHERE [Id] = '3c31b307-1e39-4ee1-b738-70924ff8ba5c'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='5c8c92c1-69a4-4270-86ef-965b028e9b62' WHERE [Id] = '1b962e48-20bc-442f-b35c-71d1453f39bf'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='94df2526-b279-45f1-9e18-4b7ecf9ccc74' WHERE [Id] = '7ccc3239-ecf8-4f23-8577-74f525bcb969'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='07fa7435-8473-4c88-a7b2-cc74459eea37' WHERE [Id] = '1308a489-42ff-42d8-b8d6-756de882354e'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='0c43af23-2c0b-4fa4-9d45-d191aaee1e30' WHERE [Id] = '92c95752-168b-45ce-87aa-76027269477f'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='df0ba5b7-1a15-4570-a7cc-0a70c5365bdb' WHERE [Id] = '7d9c8215-6979-4913-9d03-76171e7a8742'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='f8119583-e06e-491b-922c-42740cdd107b' WHERE [Id] = 'c6d67907-9691-4ad0-aaca-78fdab7ec9d7'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='b418b3ca-ad06-4e2d-b568-f98a0a2e3ce1' WHERE [Id] = 'e6f55ba2-7c70-4c5d-adb4-796a830be3f2'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='ab9f8517-896f-4798-85d6-7889b871ccf5' WHERE [Id] = 'fc7425e4-3646-48ef-b018-7dfe18a72d8d'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='faae310e-f91d-47ff-8d83-7e71973a8347' WHERE [Id] = 'df6baa22-4dce-4c5d-9bf2-8101aaa373a1'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='e3c73832-259b-4d18-b911-80e492ee25bc' WHERE [Id] = 'c04c7ba4-a9fe-4f23-a942-84209cd0effe'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='29b86b5f-5f4f-4647-b48e-67447728e1e9' WHERE [Id] = '3650fbb3-2af9-49bf-81af-8496222dc2ed'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='042bf1d4-3653-43e3-9165-d562afce65a2' WHERE [Id] = '3b77f25f-eca7-4c63-bc20-84e9c81d8e31'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='06222155-b104-4580-821f-47a1c61294db' WHERE [Id] = 'c949c093-79b0-4e61-8a18-858c39fd3def'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='e1f259e6-cd9d-43ec-83c8-c962a2d96d86' WHERE [Id] = 'dd2ecd98-effa-4d70-b3aa-868d240902eb'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='6d49bec5-dbbf-4a59-a7eb-3514f46d7435' WHERE [Id] = '88e76ea0-15c3-46be-92c2-8d81742c020c'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='f6595fc4-2bc0-4ea4-9af4-2014950d4850' WHERE [Id] = 'dc54b004-2983-4e7c-baeb-8de84d4a7823'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='1ea04ebb-f053-4da2-9a13-5b9da55b3d3b' WHERE [Id] = '6c398fb8-6590-46d4-8f8a-90cc2a9de3af'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='fc009cf6-f40e-4db2-8f08-af1b6a222336' WHERE [Id] = '418a474e-0ef6-46ee-aa2a-92026e025a5c'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='d381088e-d1b8-4e46-b9e1-42eaa20e947d' WHERE [Id] = '91c7fd5b-467b-4088-a015-932129a76d39'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='dd2a340f-c159-4b0b-8cb7-5fe347b1e18c' WHERE [Id] = '9acffe01-e5c8-4814-87a5-961377b3e869'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='d3bc18c4-5a45-43dc-83ac-772ad3d15b8c' WHERE [Id] = '101c69a2-1f79-4cb3-a300-9810a156403a'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='e432c785-55e2-4050-8ecb-42b5ef9d7799' WHERE [Id] = '036038c3-a963-46c6-a6b7-9c04649a7590'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='717583bc-914b-4ae5-a122-9b3ad117de15' WHERE [Id] = 'd6062a15-3bb7-453f-8f32-9c866cf11bf0'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='f0b04d9f-a811-42b9-b536-0041d874bc12' WHERE [Id] = '1fb15f81-6436-438a-aa0f-a06fe7582303'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='18083a0d-fe1f-4864-b417-e71833e4ab76' WHERE [Id] = '35a0ab4c-8175-420b-96af-a08ad135a82d'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='7e6c8173-5a4a-4e63-bedb-8931022c9e34' WHERE [Id] = 'ba1709b2-4e2d-4f93-a134-a0e6ebdffc0f'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='2657986b-cfe4-4482-ba05-137789eca56c' WHERE [Id] = 'f664fbf1-8801-44d0-9f83-a3adf982e2c9'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='1abedc66-03f8-4d90-b990-a2545f060468' WHERE [Id] = 'e4bb658a-16fc-40f8-9588-a400c5e07bad'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='cd1fc0cc-a503-43f2-85c7-b46086ed07cf' WHERE [Id] = 'd55370db-4896-4ded-a694-a83b4690dfd3'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='4d189165-fe13-46fd-88b5-600638faa653' WHERE [Id] = 'cd7d0f2b-a889-44a1-afd5-aa235fe064a6'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='4a11a7a3-643d-4a8b-a700-a4aceab17aa2' WHERE [Id] = '95b930c9-7c51-48ff-ab43-aa993e32df55'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='792b9f9c-46cb-4f0d-b070-3fbb07041466' WHERE [Id] = 'b27ad6f2-5ae8-4f21-a921-ac67a0726c4a'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='0af315bb-75f2-4ba1-96b5-28043f52df1d' WHERE [Id] = 'b8a416bc-f773-4254-96cb-b42948dc77eb'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='9a2ac278-d95e-408b-814d-0519c9cb4e84' WHERE [Id] = '437c997e-2b72-47d6-bd70-b5d1b27057c7'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='ec8918f8-de45-4b48-9b77-5889aad5901e' WHERE [Id] = 'c6434225-5bca-4e2e-a7a6-b61ad2be56f0'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='3057bff9-a802-45d1-a56e-0cd017292f67' WHERE [Id] = '52186a97-72ec-4a73-9a3c-b69c9c2ab0d0'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='613a2353-ded0-4106-817e-d577028b3e96' WHERE [Id] = '468fdfc6-214c-47df-83f4-b88a2da60dff'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='72c7f163-9b52-4a9d-ac43-707a7a3890ca' WHERE [Id] = 'ba2902af-12ee-47d4-bebf-b92372f63ccc'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='535ebcc8-d76a-4466-ad69-cc826e4b30f5' WHERE [Id] = 'c939a018-5fb1-4078-8064-bb99d0a436c8'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='04c01826-22e0-4f3a-82ed-acf9c689e8d1' WHERE [Id] = 'f0661b24-96df-4178-94ea-bc095fae5dc2'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='630d2792-040c-4c61-b795-0146aa41fcbe' WHERE [Id] = '2a4f0c3f-c06c-4253-8dbf-bcc469450943'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='357ab66a-adec-4b02-9704-2ea9650f85f4' WHERE [Id] = '8ce6b344-31ce-4a01-b2ac-bdb7c01fb7b9'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='e9c2bf95-84c1-4bb2-8636-753dab9db56c' WHERE [Id] = '3bef7a3a-e310-4bb6-97c1-bee5fee8c4f1'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='bdbd0fca-2844-40ba-9b0c-1cae51f825f1' WHERE [Id] = '809e37e0-e538-441b-bcfc-bf482ffe04a9'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='68aecbfc-e4b3-47d8-ae9d-937ea7cbe9bc' WHERE [Id] = '0dff4da5-1cc1-4a60-a1f4-c0f6847256c2'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='978615ab-f413-4667-b6c1-8e5c4992f76e' WHERE [Id] = '43259e17-2b06-4e3d-85a7-c48fd5fa8773'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='06222155-b104-4580-821f-47a1c61294db' WHERE [Id] = '8b7a3613-b3d7-44a6-b945-c65997f4a758'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='09eb14a5-f01e-4cd6-bb8b-cb1cc738cecb' WHERE [Id] = '2e65a423-2f7d-4a2d-ac5b-c7b58134832a'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='4d189165-fe13-46fd-88b5-600638faa653' WHERE [Id] = '05da7fe3-b4ba-4432-9bd2-c7f9456fafc8'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='bec8e5f3-e501-4fcb-b357-baf46e3ac6bf' WHERE [Id] = '1996bc4f-775a-49d0-87ee-c8e5bd60c346'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='b1393ffb-cb68-4c93-83ad-2400b70744ea' WHERE [Id] = '93d334a9-35d7-4304-90f4-cb8f0ec94b26'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='b99e3f4c-4cce-4113-88ed-441f8e856724' WHERE [Id] = '9f39b73d-0d4e-4cbf-8965-cc64a516cfe3'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='929cbb09-3bc5-4a14-90ec-293e0b41d644' WHERE [Id] = '9cc87c43-65e0-434a-a37c-cf8d2b80e601'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='0d03b50e-0a4f-4c34-8d5c-d5a1dc0a671b' WHERE [Id] = '1f3fd523-a92d-4080-b62e-d13f52d110d6'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='efc888d7-ea23-4cf0-b475-38e01ac36ded' WHERE [Id] = '88a4f71a-e76d-4786-8e80-d2b89664c22e'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='caa307ed-bc76-417d-8458-499afa0d874f' WHERE [Id] = 'a0938374-1ade-44cb-afcd-d2d0e1a97eaa'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='2c2693b5-960b-485e-bf19-c30cffd41b13' WHERE [Id] = '2e6fb4a1-60ac-4786-9df0-d4045abc4ce9'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='d03a767c-fd12-46a5-9593-56edb17233f8' WHERE [Id] = '6e688c39-f989-4097-b2af-d4d9bc00ea3c'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='2fa8255b-2d55-4a36-baa4-35e66aad1342' WHERE [Id] = 'f5a4b838-8bb9-4493-ac91-d5df5fb70614'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='66ded812-b1d6-4ed2-a456-d8c2706304e6' WHERE [Id] = '7e547226-0b66-4e36-baf6-d6985b45cc6f'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='82082a87-6217-43fa-93ff-553fe1b30bd1' WHERE [Id] = 'd93841c9-3dff-41cc-8d46-db95f012194e'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='ecceb66b-e48d-4e6c-be70-199512d6b7c8' WHERE [Id] = '1a054fb9-9b28-4303-b8a4-e4476cd753d1'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='d381088e-d1b8-4e46-b9e1-42eaa20e947d' WHERE [Id] = '2a9b8188-9d4e-4568-bf1a-e68aa9353b6f'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='442d0fc7-441d-4efb-a5aa-920ff9a4ef1a' WHERE [Id] = '2d27bd1e-6f9a-4f21-bcea-e6cf8f293ff3'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='f8c35512-fe98-49c5-bbeb-5a9951c89b3e' WHERE [Id] = 'ac053fa0-8a7e-4182-913f-e717916d6143'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='9a2ac278-d95e-408b-814d-0519c9cb4e84' WHERE [Id] = '3672c7e5-4a53-468d-984c-e795305899d3'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='91c61719-9388-4675-a3b8-aee80cd67a08' WHERE [Id] = '586d954c-f7ad-4ba8-acad-e91381697252'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='b093c5d5-7963-4832-acef-ec1c6aa230bb' WHERE [Id] = 'c038546a-6114-4f52-bb38-e9c0a8cfa617'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='cbfb5f40-8e33-4067-9c69-42cd773da415' WHERE [Id] = '33fa5dd9-2812-4e8d-b1bb-eba38395738b'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='87d86fdb-5c20-46d8-9d4c-0328c652069a' WHERE [Id] = '35dd8d5e-c55e-4a35-b258-f037f98f16e7'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='e7c1fe82-5bf7-410b-927e-d77f6f64ea28' WHERE [Id] = '7e35bdf8-11f4-47da-8f29-f1a9209cd05a'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='26961579-4c1d-445f-978e-434e67a51596' WHERE [Id] = '9778738e-78bc-4be2-9521-f3816762936e'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='5fa9c0d9-5f96-4c14-ac4f-107d4b1a3e43' WHERE [Id] = 'fc2dc18a-5815-401e-8c4b-f3873cb96cf6'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='ebf56b7b-03c9-4c2f-8c9a-c1e5308a2b3f' WHERE [Id] = 'cd86a397-9d3d-423b-a46f-f3924e3e150f'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='dbee4618-a82b-4876-b3ee-4e74c2e12f61' WHERE [Id] = '1bf65b04-fcd4-4615-aba0-f437c13f96f5'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='3b732284-588f-473b-a212-b33ffa1e9835' WHERE [Id] = 'b3c40ebf-bc9e-4bae-8b7b-f4ed7ab09557'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='1250e518-a90c-44d6-b61d-106157a2016f' WHERE [Id] = 'bfa784a0-ccbf-434c-81d8-f53fa33c429d'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='4a6b2ea6-3614-418a-ad8b-8d6ddf031b7d' WHERE [Id] = '4d9b39ad-98d9-4a8f-b580-f602b0f5c772'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='e2a7554f-e50c-402a-91f7-c868ab7b6019' WHERE [Id] = '7405fb4e-d2e5-404e-80fb-fde471cd9977'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='113e0e69-f905-482e-a270-54153a98451a' WHERE [Id] = 'f32daa96-582f-4ed0-85aa-fe4e3a332ba5'
UPDATE [dbo].[MDLocation] SET [MarsLocationId]='fe35991c-1cec-4905-aba6-a90042b30762' WHERE [Id] = 'a6f72906-a3b0-47ac-a227-ffac67503fed'
PRINT(N'Operation applied to 159 rows out of 159')

PRINT(N'Add constraints to [dbo].[MDLocation]')
ALTER TABLE [dbo].[MDLocation] CHECK CONSTRAINT [FK_dbo.MDLocation_dbo.MDLocation_LocationParentId]
COMMIT TRANSACTION
GO
");

        }

        public override void Down()
        {
            DropColumn("dbo.MDLocation", "MarsLocationId");
        }
    }
}
