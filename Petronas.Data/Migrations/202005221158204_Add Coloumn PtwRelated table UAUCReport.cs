namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddColoumnPtwRelatedtableUAUCReport : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "PtwRelated", c => c.Boolean());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "PtwRelated");
        }
    }
}
