namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddnewColumnIsProcessAreatoMDLocationtable : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MDLocation", "IsProcessArea", c => c.Boolean());
        }

        public override void Down()
        {
            DropColumn("dbo.MDLocation", "IsProcessArea");
        }
    }
}
