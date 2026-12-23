namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Petronas9 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReportOtherObserver", "DisplayName", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReportOtherObserver", "DisplayName");
        }
    }
}
