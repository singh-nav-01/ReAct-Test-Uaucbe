namespace Petronas.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class update_UAUCReport_publicform : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "ObserverEmail", c => c.String());
            AddColumn("dbo.UAUCReport", "ZetoRulesNo", c => c.String());
            AddColumn("dbo.UAUCReport", "IsResolveMySelf", c => c.Boolean());
            AddColumn("dbo.UAUCReport", "IsGeneratedByPublicForm", c => c.Boolean());
        }
        
        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "IsGeneratedByPublicForm");
            DropColumn("dbo.UAUCReport", "IsResolveMySelf");
            DropColumn("dbo.UAUCReport", "ZetoRulesNo");
            DropColumn("dbo.UAUCReport", "ObserverEmail");
        }
    }
}
