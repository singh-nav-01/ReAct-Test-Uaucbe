namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddLocationId2ManHourTable : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCAnalyticManhours", "LocationId", c => c.Guid());
            CreateIndex("dbo.UAUCAnalyticManhours", "LocationId");
            AddForeignKey("dbo.UAUCAnalyticManhours", "LocationId", "dbo.MDLocation", "Id");
        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCAnalyticManhours", "LocationId", "dbo.MDLocation");
            DropIndex("dbo.UAUCAnalyticManhours", new[] { "LocationId" });
            DropColumn("dbo.UAUCAnalyticManhours", "LocationId");
        }
    }
}
