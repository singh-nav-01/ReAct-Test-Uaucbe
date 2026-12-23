namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddCloumnMDEnterpriseIdforUAUCReport : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "MDEnterpriseId", c => c.Guid(nullable: false));
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "MDEnterpriseId");
        }
    }
}
