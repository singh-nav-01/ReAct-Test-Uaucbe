namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Add_FK_SponsoringDepartmentId : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.UAUCReport", "SponsoringDepartmentId");
            //AddForeignKey("dbo.UAUCReport", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            var sqlCommand = @"ALTER TABLE dbo.UAUCReport
                            WITH NOCHECK ADD CONSTRAINT [FK_dbo.UAUCReport_dbo.MDLocation_SponsoringDepartmentId]
                            FOREIGN KEY (SponsoringDepartmentId) REFERENCES dbo.MDLocation(Id);";
            Sql(sqlCommand);
        }

        public override void Down()
        {

            //DropForeignKey("dbo.UAUCReport", "SponsoringDepartmentId", "dbo.MDLocation");
            var sqlCommand = @"ALTER TABLE dbo.UAUCReport
                            DROP CONSTRAINT [FK_dbo.UAUCReport_dbo.MDLocation_SponsoringDepartmentId];";
            Sql(sqlCommand);
            DropIndex("dbo.UAUCReport", new[] { "SponsoringDepartmentId" });
        }
    }
}
