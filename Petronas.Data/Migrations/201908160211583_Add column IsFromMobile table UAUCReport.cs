namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddcolumnIsFromMobiletableUAUCReport : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "IsFromMobile", c => c.Boolean());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "IsFromMobile");
        }
    }
}
