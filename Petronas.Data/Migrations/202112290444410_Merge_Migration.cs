namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Merge_Migration : DbMigration
    {
        public override void Up()
        {

        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "LocationPdtId");
        }
    }
}
