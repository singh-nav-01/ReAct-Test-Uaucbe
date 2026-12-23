namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class AddMDEmailSendingtable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MDEmailSending",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    SendingTime = c.String(),
                    AMPM = c.String(),
                    MDEnterpriseId = c.Guid(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDEmailSending_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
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
            DropForeignKey("dbo.MDEmailSending", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDEmailSending", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.MDEmailSending", new[] { "UpdatedById" });
            DropIndex("dbo.MDEmailSending", new[] { "InsertedById" });
            DropIndex("dbo.MDEmailSending", new[] { "IsDeleted" });
            DropTable("dbo.MDEmailSending",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDEmailSending_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
