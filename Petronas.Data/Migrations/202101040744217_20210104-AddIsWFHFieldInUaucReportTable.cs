namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class _20210104AddIsWFHFieldInUaucReportTable : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "IsWFH", c => c.Boolean(nullable: false));
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "IsWFH");
        }
    }
}
