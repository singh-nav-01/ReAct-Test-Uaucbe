namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddForeinKeyLocationId : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.UAUCReport", "LocationId");
            AddForeignKey("dbo.UAUCReport", "LocationId", "dbo.MDLocation", "Id");
        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCReport", "LocationId", "dbo.MDLocation");
            DropIndex("dbo.UAUCReport", new[] { "LocationId" });
        }
    }
}
