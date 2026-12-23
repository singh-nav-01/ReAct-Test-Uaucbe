namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddTenantCareforMDEnterPriseUserProfileUAUCReport : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetUsers", "IsTenantCare", c => c.Boolean());
            AddColumn("dbo.MDEnterprise", "IsTenantCare", c => c.Boolean());
            AddColumn("dbo.UAUCReport", "TenantCareUserId", c => c.Guid());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "TenantCareUserId");
            DropColumn("dbo.MDEnterprise", "IsTenantCare");
            DropColumn("dbo.AspNetUsers", "IsTenantCare");
        }
    }
}
