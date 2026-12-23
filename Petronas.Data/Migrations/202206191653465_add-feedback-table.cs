namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class addfeedbacktable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Feedback",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Comment = c.String(),
                    Category = c.String(),
                    Rating = c.Int(nullable: false),
                    RunningNumber = c.Int(nullable: false),
                    ReferenceNumber = c.String(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_Feedback_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

        }

        public override void Down()
        {
            DropForeignKey("dbo.Feedback", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.Feedback", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.Feedback", new[] { "UpdatedById" });
            DropIndex("dbo.Feedback", new[] { "InsertedById" });
            DropIndex("dbo.Feedback", new[] { "IsDeleted" });
            DropTable("dbo.Feedback",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_Feedback_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
