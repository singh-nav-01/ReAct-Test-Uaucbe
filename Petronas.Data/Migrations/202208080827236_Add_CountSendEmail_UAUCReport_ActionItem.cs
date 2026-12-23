namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Add_CountSendEmail_UAUCReport_ActionItem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ActionItem", "CountSendEmail", c => c.Int(nullable: false));
            AddColumn("dbo.UAUCReport", "CountSendEmail", c => c.Int(nullable: false));
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "CountSendEmail");
            DropColumn("dbo.ActionItem", "CountSendEmail");
        }
    }
}
