namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddCompanyFieldIntoUaucReport : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "Company", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "Company");
        }
    }
}
