namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddcolumnEmailTenantCarefortableLocation : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MDLocation", "EmailTenantCare", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.MDLocation", "EmailTenantCare");
        }
    }
}
