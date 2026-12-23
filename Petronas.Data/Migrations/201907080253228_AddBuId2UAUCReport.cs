namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddBuId2UAUCReport : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "BuId", c => c.Guid());
            CreateIndex("dbo.UAUCReport", "BuId");
            AddForeignKey("dbo.UAUCReport", "BuId", "dbo.MDEnterprise", "Id");
        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCReport", "BuId", "dbo.MDEnterprise");
            DropIndex("dbo.UAUCReport", new[] { "BuId" });
            DropColumn("dbo.UAUCReport", "BuId");
        }
    }
}
