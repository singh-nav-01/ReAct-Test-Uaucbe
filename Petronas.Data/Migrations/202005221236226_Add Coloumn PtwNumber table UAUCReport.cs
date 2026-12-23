namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddColoumnPtwNumbertableUAUCReport : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "PtwNumber", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "PtwNumber");
        }
    }
}
