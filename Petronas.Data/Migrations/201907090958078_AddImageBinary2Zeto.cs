namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddImageBinary2Zeto : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCAnalyticZeto", "Image", c => c.Binary());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCAnalyticZeto", "Image");
        }
    }
}
