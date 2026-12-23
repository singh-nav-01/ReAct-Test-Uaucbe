namespace Petronas.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_filed_Email_FiveStarRatingSubmission : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.FiveStarRatingSubmission", new[] { "UserId" });
            AddColumn("dbo.FiveStarRatingSubmission", "UserEmail", c => c.String());
            AlterColumn("dbo.FiveStarRatingSubmission", "UserId", c => c.Guid());
            CreateIndex("dbo.FiveStarRatingSubmission", "UserId");
        }
        
        public override void Down()
        {
            DropIndex("dbo.FiveStarRatingSubmission", new[] { "UserId" });
            AlterColumn("dbo.FiveStarRatingSubmission", "UserId", c => c.Guid(nullable: false));
            DropColumn("dbo.FiveStarRatingSubmission", "UserEmail");
            CreateIndex("dbo.FiveStarRatingSubmission", "UserId");
        }
    }
}
