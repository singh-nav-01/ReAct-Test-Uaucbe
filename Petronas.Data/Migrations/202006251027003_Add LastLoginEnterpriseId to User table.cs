namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddLastLoginEnterpriseIdtoUsertable : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetUsers", "LastLoginEnterpriseId", c => c.Guid());
        }

        public override void Down()
        {
            DropColumn("dbo.AspNetUsers", "LastLoginEnterpriseId");
        }
    }
}
