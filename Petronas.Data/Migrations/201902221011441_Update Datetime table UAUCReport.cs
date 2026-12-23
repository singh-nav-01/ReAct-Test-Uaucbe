namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class UpdateDatetimetableUAUCReport : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.UAUCReport", "ObservationDateTime", c => c.DateTime());
        }

        public override void Down()
        {
            AlterColumn("dbo.UAUCReport", "ObservationDateTime", c => c.DateTime(nullable: false));
        }
    }
}
