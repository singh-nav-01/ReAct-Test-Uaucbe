namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddcolumnIsHideForUAUCtableMDLocation : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MDLocation", "IsHideForUAUC", c => c.Boolean());
        }

        public override void Down()
        {
            DropColumn("dbo.MDLocation", "IsHideForUAUC");
        }
    }
}
