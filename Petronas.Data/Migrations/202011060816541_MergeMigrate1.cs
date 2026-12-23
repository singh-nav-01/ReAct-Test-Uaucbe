namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class MergeMigrate1 : DbMigration
    {
        public override void Up()
        {
            //AddColumn("dbo.MDLocation", "StartDate", c => c.DateTime());
            //AddColumn("dbo.MDLocation", "EndDate", c => c.DateTime());
            //AddColumn("dbo.UAUCReportChecklist", "Remark", c => c.String());
        }

        public override void Down()
        {
            //DropColumn("dbo.UAUCReportChecklist", "Remark");
            //DropColumn("dbo.MDLocation", "EndDate");
            //DropColumn("dbo.MDLocation", "StartDate");
        }
    }
}
