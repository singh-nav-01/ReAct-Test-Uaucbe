namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddNewColumnIsOfflineModeForUAUCReport : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "IsOfflineMode", c => c.Boolean());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "IsOfflineMode");
        }
    }
}
