namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Add_field_status_feedback_table : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Feedback", "Status", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.Feedback", "Status");
        }
    }
}
