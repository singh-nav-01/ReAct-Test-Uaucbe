namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddnewcolumnIsSyncFromUhseforUAUCReport : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "IsSyncFromUhse", c => c.Boolean());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "IsSyncFromUhse");
        }
    }
}
