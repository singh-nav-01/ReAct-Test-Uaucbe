namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class Add_FiveStartTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.FiveStarRatingSubmission",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    ReferenceNumber = c.String(),
                    RunningNumber = c.Int(nullable: false),
                    Rate = c.Int(nullable: false),
                    Comment = c.String(),
                    MDFiveStarRatingId = c.Guid(),
                    UserId = c.Guid(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                    ApplicationUser_Id = c.Guid(),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FiveStarRatingSubmission_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.MDFiveStarRating", t => t.MDFiveStarRatingId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .ForeignKey("dbo.AspNetUsers", t => t.ApplicationUser_Id)
                .Index(t => t.MDFiveStarRatingId)
                .Index(t => t.UserId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById)
                .Index(t => t.ApplicationUser_Id);

            CreateTable(
                "dbo.MDFiveStarRating",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    ReferenceNumber = c.String(),
                    RunningNumber = c.Int(nullable: false),
                    Name = c.String(),
                    StartDate = c.DateTime(nullable: false),
                    EndDate = c.DateTime(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDFiveStarRating_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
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
            DropForeignKey("dbo.FiveStarRatingSubmission", "ApplicationUser_Id", "dbo.AspNetUsers");
            DropForeignKey("dbo.FiveStarRatingSubmission", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.FiveStarRatingSubmission", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDFiveStarRating", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDFiveStarRating", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FiveStarRatingSubmission", "MDFiveStarRatingId", "dbo.MDFiveStarRating");
            DropForeignKey("dbo.FiveStarRatingSubmission", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.MDFiveStarRating", new[] { "UpdatedById" });
            DropIndex("dbo.MDFiveStarRating", new[] { "InsertedById" });
            DropIndex("dbo.MDFiveStarRating", new[] { "IsDeleted" });
            DropIndex("dbo.FiveStarRatingSubmission", new[] { "ApplicationUser_Id" });
            DropIndex("dbo.FiveStarRatingSubmission", new[] { "UpdatedById" });
            DropIndex("dbo.FiveStarRatingSubmission", new[] { "InsertedById" });
            DropIndex("dbo.FiveStarRatingSubmission", new[] { "IsDeleted" });
            DropIndex("dbo.FiveStarRatingSubmission", new[] { "UserId" });
            DropIndex("dbo.FiveStarRatingSubmission", new[] { "MDFiveStarRatingId" });
            DropTable("dbo.MDFiveStarRating",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDFiveStarRating_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.FiveStarRatingSubmission",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FiveStarRatingSubmission_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
