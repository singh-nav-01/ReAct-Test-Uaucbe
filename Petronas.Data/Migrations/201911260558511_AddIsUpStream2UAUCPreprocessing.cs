namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddIsUpStream2UAUCPreprocessing : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCAnalyticPreprocessing", "IsUpstream", c => c.Boolean(nullable: false));
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCAnalyticPreprocessing", "IsUpstream");
        }
    }
}
