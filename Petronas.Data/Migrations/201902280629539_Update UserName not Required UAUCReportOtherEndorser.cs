namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class UpdateUserNamenotRequiredUAUCReportOtherEndorser : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.UAUCReportOtherEndorser", "UserName", c => c.String());
        }

        public override void Down()
        {
            AlterColumn("dbo.UAUCReportOtherEndorser", "UserName", c => c.String(nullable: false));
        }
    }
}
