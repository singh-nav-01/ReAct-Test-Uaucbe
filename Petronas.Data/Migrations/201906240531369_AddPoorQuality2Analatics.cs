namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddPoorQuality2Analatics : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCAnalytic", "PoorQuality", c => c.Boolean());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCAnalytic", "PoorQuality");
        }
    }
}
