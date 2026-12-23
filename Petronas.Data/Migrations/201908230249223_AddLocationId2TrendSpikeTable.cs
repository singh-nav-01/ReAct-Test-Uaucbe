namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddLocationId2TrendSpikeTable : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCAnalyticTS", "LocationId", c => c.Guid());
            CreateIndex("dbo.UAUCAnalyticTS", "LocationId");
            AddForeignKey("dbo.UAUCAnalyticTS", "LocationId", "dbo.MDLocation", "Id");
        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCAnalyticTS", "LocationId", "dbo.MDLocation");
            DropIndex("dbo.UAUCAnalyticTS", new[] { "LocationId" });
            DropColumn("dbo.UAUCAnalyticTS", "LocationId");
        }
    }
}
