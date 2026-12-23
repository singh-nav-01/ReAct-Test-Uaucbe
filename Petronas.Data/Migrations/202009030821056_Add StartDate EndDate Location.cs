namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddStartDateEndDateLocation : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MDLocation", "StartDate", c => c.DateTime());
            AddColumn("dbo.MDLocation", "EndDate", c => c.DateTime());
        }

        public override void Down()
        {
            DropColumn("dbo.MDLocation", "EndDate");
            DropColumn("dbo.MDLocation", "StartDate");
        }
    }
}
