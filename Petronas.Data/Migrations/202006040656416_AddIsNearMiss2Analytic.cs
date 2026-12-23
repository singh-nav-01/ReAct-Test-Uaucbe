namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddIsNearMiss2Analytic : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCAnalytic", "IsNearMiss", c => c.Boolean());
            AddColumn("dbo.UAUCAnalyticNR", "IsNearMiss", c => c.Boolean());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCAnalyticNR", "IsNearMiss");
            DropColumn("dbo.UAUCAnalytic", "IsNearMiss");
        }
    }
}
