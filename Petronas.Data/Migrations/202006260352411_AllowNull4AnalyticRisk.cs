namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AllowNull4AnalyticRisk : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.UAUCAnalyticRisk", "Day30MA", c => c.Single());
            AlterColumn("dbo.UAUCAnalyticRisk", "Day30STD", c => c.Single());
            AlterColumn("dbo.UAUCAnalyticRisk", "LowerBand", c => c.Single());
            AlterColumn("dbo.UAUCAnalyticRisk", "UpperBand", c => c.Single());
        }

        public override void Down()
        {
            AlterColumn("dbo.UAUCAnalyticRisk", "UpperBand", c => c.Single(nullable: false));
            AlterColumn("dbo.UAUCAnalyticRisk", "LowerBand", c => c.Single(nullable: false));
            AlterColumn("dbo.UAUCAnalyticRisk", "Day30STD", c => c.Single(nullable: false));
            AlterColumn("dbo.UAUCAnalyticRisk", "Day30MA", c => c.Single(nullable: false));
        }
    }
}
