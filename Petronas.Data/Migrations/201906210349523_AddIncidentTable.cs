namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class AddIncidentTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.UAUCIncident",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    IncidentNo = c.String(nullable: false, maxLength: 255),
                    IncidentTitle = c.String(),
                    IncidentDescription = c.String(),
                    IncidentType = c.String(),
                    IncidentDateTime = c.DateTime(),
                    LocationName = c.String(),
                    OpuName = c.String(),
                    Status = c.String(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCIncident_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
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
            DropForeignKey("dbo.UAUCIncident", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCIncident", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.UAUCIncident", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCIncident", new[] { "InsertedById" });
            DropIndex("dbo.UAUCIncident", new[] { "IsDeleted" });
            DropTable("dbo.UAUCIncident",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCIncident_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
