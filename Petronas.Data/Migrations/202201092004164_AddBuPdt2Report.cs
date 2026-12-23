namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddBuPdt2Report : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.MDLocation", "MDEnterpriseId", "dbo.MDEnterprise");
            AddColumn("dbo.MDLocation", "MDEnterprise_Id", c => c.Guid());
            AddColumn("dbo.UAUCReport", "BuPdtId", c => c.Guid());
            CreateIndex("dbo.MDLocation", "MDEnterprisePdtId");
            CreateIndex("dbo.MDLocation", "MDEnterprise_Id");
            CreateIndex("dbo.UAUCReport", "MDEnterprisePdtId");
            CreateIndex("dbo.UAUCReport", "LocationPdtId");
            CreateIndex("dbo.UAUCReport", "BuPdtId");
            AddForeignKey("dbo.MDLocation", "MDEnterprisePdtId", "dbo.MDEnterprise", "Id");
            AddForeignKey("dbo.UAUCReport", "BuPdtId", "dbo.MDEnterprise", "Id");
            AddForeignKey("dbo.UAUCReport", "LocationPdtId", "dbo.MDLocation", "Id");
            AddForeignKey("dbo.UAUCReport", "MDEnterprisePdtId", "dbo.MDEnterprise", "Id");
            AddForeignKey("dbo.MDLocation", "MDEnterprise_Id", "dbo.MDEnterprise", "Id");
        }

        public override void Down()
        {
            DropForeignKey("dbo.MDLocation", "MDEnterprise_Id", "dbo.MDEnterprise");
            DropForeignKey("dbo.UAUCReport", "MDEnterprisePdtId", "dbo.MDEnterprise");
            DropForeignKey("dbo.UAUCReport", "LocationPdtId", "dbo.MDLocation");
            DropForeignKey("dbo.UAUCReport", "BuPdtId", "dbo.MDEnterprise");
            DropForeignKey("dbo.MDLocation", "MDEnterprisePdtId", "dbo.MDEnterprise");
            DropIndex("dbo.UAUCReport", new[] { "BuPdtId" });
            DropIndex("dbo.UAUCReport", new[] { "LocationPdtId" });
            DropIndex("dbo.UAUCReport", new[] { "MDEnterprisePdtId" });
            DropIndex("dbo.MDLocation", new[] { "MDEnterprise_Id" });
            DropIndex("dbo.MDLocation", new[] { "MDEnterprisePdtId" });
            DropColumn("dbo.UAUCReport", "BuPdtId");
            DropColumn("dbo.MDLocation", "MDEnterprise_Id");
            AddForeignKey("dbo.MDLocation", "MDEnterpriseId", "dbo.MDEnterprise", "Id");
        }
    }
}
