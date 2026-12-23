namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class addnearrepeatcolumn : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "IsNearRepeat", c => c.Boolean());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "IsNearRepeat");
        }
    }
}
