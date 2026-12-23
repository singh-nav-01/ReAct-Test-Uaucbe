namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddSubmitedDate2Analatic : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCAnalytic", "SubmittedDate", c => c.DateTime());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCAnalytic", "SubmittedDate");
        }
    }
}
