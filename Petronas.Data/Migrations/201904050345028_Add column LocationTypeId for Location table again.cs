namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddcolumnLocationTypeIdforLocationtableagain : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MDLocation", "LocationTypeId", c => c.Guid(nullable: false));
            CreateIndex("dbo.MDLocation", "LocationTypeId");
            AddForeignKey("dbo.MDLocation", "LocationTypeId", "dbo.MDLocationType", "Id");
        }

        public override void Down()
        {
            DropForeignKey("dbo.MDLocation", "LocationTypeId", "dbo.MDLocationType");
            DropIndex("dbo.MDLocation", new[] { "LocationTypeId" });
            DropColumn("dbo.MDLocation", "LocationTypeId");
        }
    }
}
