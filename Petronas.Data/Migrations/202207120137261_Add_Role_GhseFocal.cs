namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Add_Role_GhseFocal : DbMigration
    {
        public override void Up()
        {
            Sql(@"IF NOT EXISTS (SELECT * FROM AspNetRoles WHERE Name='GHSE Focal')
	            BEGIN
		            INSERT INTO AspNetRoles
		            VALUES(
		            NEWID(),
		            'GHSE Focal',
		            1,
		            0,
		            '00000000-0000-0000-0000-000000000000',
		            GETDATE(),
		            '00000000-0000-0000-0000-000000000000',
		            GETDATE(),
		            'GHSE Focal')
	            END
                GO");
        }

        public override void Down()
        {
        }
    }
}
