namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class updatelogrequest : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.LogRequests", "HttpMethod", c => c.String());
            AddColumn("dbo.LogRequests", "Exception", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.LogRequests", "Exception");
            DropColumn("dbo.LogRequests", "HttpMethod");
        }
    }
}
