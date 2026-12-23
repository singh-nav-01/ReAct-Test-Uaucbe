namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddForeikey4UAUCReport : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.UAUCReport", "MDEnterpriseId");
            AddForeignKey("dbo.UAUCReport", "MDEnterpriseId", "dbo.MDEnterprise", "Id");
        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCReport", "MDEnterpriseId", "dbo.MDEnterprise");
            DropIndex("dbo.UAUCReport", new[] { "MDEnterpriseId" });
        }
    }
}
