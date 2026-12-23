namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class dataprsbuser : DbMigration
    {
        public override void Up()
        {
            Sql(@"
IF NOT EXISTS (SELECT
			*
		FROM AspNetUsers anu
		WHERE anu.Email = 'PRSB.HSE@petronas.com.my')
BEGIN

	DECLARE @UserId UNIQUEIDENTIFIER = NEWID()

	INSERT INTO [dbo].[AspNetUsers] ([id]
	, [FirstName]
	, [LastName]
	, [DisplayName]
	, [LastLoginDate]
	, [ThumbnailPhoto]
	, [IsActive]
	, [IsDeleted]
	, [InsertedById]
	, [InsertedAt]
	, [UpdatedById]
	, [UpdatedAt]
	, [CredentialSourceId]
	, [Email]
	, [EmailConfirmed]
	, [PasswordHash]
	, [SecurityStamp]
	, [PhoneNumber]
	, [PhoneNumberConfirmed]
	, [TwoFactorEnabled]
	, [LockoutEndDateUtc]
	, [LockoutEnabled]
	, [AccessFailedCount]
	, [UserName]
	, [Pin]
	, [SuperiorLevel1]
	, [DepartmentId]
	, [LastLoginEnterpriseId]
	, [SubDepartmentId])
		VALUES (@UserId, 'PRSB', 'HSE', 'PRSB HSE', GETDATE(), NULL, 1, 0, '00000000-0000-0000-0000-000000000000', GETDATE(), '00000000-0000-0000-0000-000000000000', GETDATE(), NULL, 'PRSB.HSE@petronas.com.my', 1, NULL, NULL, NULL, 0, 0, NULL, 0, 0, 'PRSB.HSE', NULL, NULL, NULL, NULL, NULL)


	DECLARE @ROLE_ID UNIQUEIDENTIFIER = (SELECT
			a.id
		FROM AspNetRoles a
		WHERE a.Name = 'UAUC Reporter')

	INSERT INTO [dbo].[AspNetUserRoles] ([UserId]
	, [RoleId])
		VALUES (@UserId, @ROLE_ID)

	DECLARE @ENTERPRISE_ID UNIQUEIDENTIFIER = (SELECT
			a.id
		FROM MDEnterprise a
		WHERE a.Name LIKE '%PRSB%')

	DECLARE @ROLE_GROUP_PROPERTY_ID UNIQUEIDENTIFIER = (SELECT TOP 1
			a.id
		FROM MDRoleGroupProperty a
		WHERE a.RoleId = @ROLE_ID
		AND a.MDEnterpriseId = @ENTERPRISE_ID)


	INSERT INTO [dbo].[RoleGroupPropertyUserMapping] ([id]
	, [UserId]
	, [RoleGroupPropertyId]
	, [IsActive]
	, [IsDeleted]
	, [InsertedById]
	, [InsertedAt]
	, [UpdatedById]
	, [UpdatedAt])
		VALUES (NEWID(), @UserId, @ROLE_GROUP_PROPERTY_ID, 1, 0, '00000000-0000-0000-0000-000000000000', GETDATE(), '00000000-0000-0000-0000-000000000000', GETDATE())

	INSERT INTO MDEnterpriseUserMapping (id, UserId, MDEnterpriseId, IsActive, IsDeleted, InsertedById, InsertedAt, UpdatedById, UpdatedAt)
		VALUES (NEWID(), @UserId, @ENTERPRISE_ID, 1, 0, '00000000-0000-0000-0000-000000000000', GETDATE(), '00000000-0000-0000-0000-000000000000', GETDATE());

END");
        }

        public override void Down()
        {
        }
    }
}
