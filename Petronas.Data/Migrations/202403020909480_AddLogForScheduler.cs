namespace Petronas.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddLogForScheduler : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.SchedulerJobs", "RetryTime", c => c.DateTime());
            AddColumn("dbo.SchedulerJobs", "Log", c => c.String());
            AddColumn("dbo.SchedulerJobs", "RetryCount", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.SchedulerJobs", "RetryCount");
            DropColumn("dbo.SchedulerJobs", "Log");
            DropColumn("dbo.SchedulerJobs", "RetryTime");
        }
    }
}
