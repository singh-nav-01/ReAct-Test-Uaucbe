namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddResumptionAuthorityRole : DbMigration
    {
        public override void Up()
        {
            Sql(@"IF NOT EXISTS (SELECT * FROM AspNetRoles WHERE Name='UAUC Resumption Authority')
	BEGIN
		INSERT INTO AspNetRoles
		VALUES(
		'0139B4E7-23B8-4F5E-A9C5-FAF29B949A54',
		'UAUC Resumption Authority',
		1,
		0,
		'00000000-0000-0000-0000-000000000000',
		GETDATE(),
		'00000000-0000-0000-0000-000000000000',
		GETDATE(),
		'UAUC Resumption Authority')
	END
GO");
        }

        public override void Down()
        {
        }
    }
}
