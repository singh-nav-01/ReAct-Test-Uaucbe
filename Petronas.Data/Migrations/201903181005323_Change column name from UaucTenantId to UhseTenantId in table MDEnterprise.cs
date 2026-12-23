namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class ChangecolumnnamefromUaucTenantIdtoUhseTenantIdintableMDEnterprise : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MDEnterprise", "UhseTenantId", c => c.Guid(nullable: false));
            DropColumn("dbo.MDEnterprise", "UaucTenantId");
        }

        public override void Down()
        {
            AddColumn("dbo.MDEnterprise", "UaucTenantId", c => c.Guid(nullable: false));
            DropColumn("dbo.MDEnterprise", "UhseTenantId");
        }
    }
}
