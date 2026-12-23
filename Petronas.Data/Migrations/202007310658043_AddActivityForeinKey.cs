namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddActivityForeinKey : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.UAUCReportActivities", "ActivityId");
            var sqlCommand = @"ALTER TABLE dbo.UAUCReportActivities
                            WITH NOCHECK ADD CONSTRAINT [FK_dbo.UAUCReportActivities_dbo.MDActivity_ActivityId]
                            FOREIGN KEY (ActivityId) REFERENCES dbo.MDActivity(Id);";
            Sql(sqlCommand);
        }

        public override void Down()
        {
            var sqlCommand = @"ALTER TABLE dbo.UAUCReportActivities
                            DROP CONSTRAINT [FK_dbo.UAUCReportActivities_dbo.MDActivity_ActivityId];";
            Sql(sqlCommand);
            DropIndex("dbo.UAUCReportActivities", new[] { "ActivityId" });
        }
    }
}
