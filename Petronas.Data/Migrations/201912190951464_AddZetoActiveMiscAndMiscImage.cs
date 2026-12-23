namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddZetoActiveMiscAndMiscImage : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCAnalyticZeto", "IsActiveMisc", c => c.Boolean(nullable: false));
            AddColumn("dbo.UAUCAnalyticZeto", "MiscImage", c => c.Binary());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCAnalyticZeto", "MiscImage");
            DropColumn("dbo.UAUCAnalyticZeto", "IsActiveMisc");
        }
    }
}
