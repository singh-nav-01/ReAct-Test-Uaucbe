namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Add_SubmitDateSend_UaucReport_ActionItem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ActionItem", "SubmitDateSendEmail", c => c.DateTime());
            AddColumn("dbo.UAUCReport", "SubmitDateSendEmail", c => c.DateTime());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "SubmitDateSendEmail");
            DropColumn("dbo.ActionItem", "SubmitDateSendEmail");
        }
    }
}
