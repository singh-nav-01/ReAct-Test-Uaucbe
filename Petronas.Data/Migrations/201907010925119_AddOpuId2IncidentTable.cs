namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddOpuId2IncidentTable : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCIncident", "OpuId", c => c.Guid());
            CreateIndex("dbo.UAUCIncident", "OpuId");
            AddForeignKey("dbo.UAUCIncident", "OpuId", "dbo.MDEnterprise", "Id");
        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCIncident", "OpuId", "dbo.MDEnterprise");
            DropIndex("dbo.UAUCIncident", new[] { "OpuId" });
            DropColumn("dbo.UAUCIncident", "OpuId");
        }
    }
}
