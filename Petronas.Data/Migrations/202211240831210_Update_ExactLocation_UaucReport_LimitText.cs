namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Update_ExactLocation_UaucReport_LimitText : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.UAUCReport", "ExactLocation", c => c.String());
        }

        public override void Down()
        {
            AlterColumn("dbo.UAUCReport", "ExactLocation", c => c.String(maxLength: 255));
        }
    }
}
