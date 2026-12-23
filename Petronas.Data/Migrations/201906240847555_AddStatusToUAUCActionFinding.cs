namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddStatusToUAUCActionFinding : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ActionItem", "Status", c => c.String());
            AddColumn("dbo.Finding", "Status", c => c.String());
            AddColumn("dbo.UAUCReport", "Status", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "Status");
            DropColumn("dbo.Finding", "Status");
            DropColumn("dbo.ActionItem", "Status");
        }
    }
}
