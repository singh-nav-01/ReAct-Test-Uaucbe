namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddnewColumnIsProcessAreatoUAUCReporttable : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "IsProcessArea", c => c.Boolean());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "IsProcessArea");
        }
    }
}
