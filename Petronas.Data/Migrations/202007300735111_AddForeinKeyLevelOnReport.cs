namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddForeinKeyLevelOnReport : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.UAUCReport", "LevelId");
            AddForeignKey("dbo.UAUCReport", "LevelId", "dbo.EnumerationItem", "Id");
        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCReport", "LevelId", "dbo.EnumerationItem");
            DropIndex("dbo.UAUCReport", new[] { "LevelId" });
        }
    }
}
