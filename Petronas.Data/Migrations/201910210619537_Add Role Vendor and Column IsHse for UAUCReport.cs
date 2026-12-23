namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddRoleVendorandColumnIsHseforUAUCReport : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "IsHse", c => c.Boolean());

            //Sql(@"IF NOT EXISTS (SELECT * FROM AspNetRoles WHERE Name='UAUC Vendor')
            //     BEGIN
            //      INSERT INTO AspNetRoles
            //      VALUES(
            //      NEWID(),
            //      'UAUC Vendor',
            //      1,
            //      0,
            //      '00000000-0000-0000-0000-000000000000',
            //      GETDATE(),
            //      '00000000-0000-0000-0000-000000000000',
            //      GETDATE(),
            //      'UAUC Vendor')
            //     END
            //    GO");
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "IsHse");
        }
    }
}
