namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Petronas10 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReportChecklist", "Remark", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReportChecklist", "Remark");
        }
    }
}
