namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddcolumnUaucTenantIdfortableMDEnterprise : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MDEnterprise", "UaucTenantId", c => c.Guid(nullable: false));
        }

        public override void Down()
        {
            DropColumn("dbo.MDEnterprise", "UaucTenantId");
        }
    }
}
