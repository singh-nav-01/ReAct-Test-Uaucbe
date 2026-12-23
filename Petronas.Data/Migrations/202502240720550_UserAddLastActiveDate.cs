namespace Petronas.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UserAddLastActiveDate : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetUsers", "LastActiveDate", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.AspNetUsers", "LastActiveDate");
        }
    }
}
