namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class changecolumnnameAMPMtoHourPeriodsinMDEmailSendingtable : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MDEmailSending", "HourPeriods", c => c.String());
            DropColumn("dbo.MDEmailSending", "AMPM");
        }

        public override void Down()
        {
            AddColumn("dbo.MDEmailSending", "AMPM", c => c.String());
            DropColumn("dbo.MDEmailSending", "HourPeriods");
        }
    }
}
