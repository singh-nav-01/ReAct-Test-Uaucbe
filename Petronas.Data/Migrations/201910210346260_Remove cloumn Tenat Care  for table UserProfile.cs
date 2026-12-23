namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class RemovecloumnTenatCarefortableUserProfile : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.AspNetUsers", "IsTenantCare");
        }

        public override void Down()
        {
            AddColumn("dbo.AspNetUsers", "IsTenantCare", c => c.Boolean());
        }
    }
}
