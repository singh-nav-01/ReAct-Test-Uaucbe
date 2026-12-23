namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddLocationPdtId_UAUCReport : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "LocationPdtId", c => c.Guid());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "LocationPdtId");
        }
    }
}
