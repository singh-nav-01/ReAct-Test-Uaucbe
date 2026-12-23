namespace Petronas.Data.Migrations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity.Infrastructure.Annotations;
    using System.Data.Entity.Migrations;
    
    public partial class AddNewTableTypeOfPersonandupdatecolumnActivityPerformedBy : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MDTypeOfPersons",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        TypeOfPerson = c.String(),
                        Description = c.String(),
                        IsActive = c.Boolean(nullable: false),
                        IsDeleted = c.Boolean(nullable: false),
                        InsertedById = c.Guid(nullable: false),
                        InsertedAt = c.DateTime(nullable: false),
                        UpdatedById = c.Guid(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDTypeOfPerson_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);
            Sql("UPDATE dbo.UAUCReport SET ActivityPerformedBy = NULL WHERE ActivityPerformedBy IS NOT NULL");
            AlterColumn("dbo.UAUCReport", "ActivityPerformedBy", c => c.Guid());
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.MDTypeOfPersons", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDTypeOfPersons", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.MDTypeOfPersons", new[] { "UpdatedById" });
            DropIndex("dbo.MDTypeOfPersons", new[] { "InsertedById" });
            DropIndex("dbo.MDTypeOfPersons", new[] { "IsDeleted" });
            AlterColumn("dbo.UAUCReport", "ActivityPerformedBy", c => c.String());
            DropTable("dbo.MDTypeOfPersons",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDTypeOfPerson_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
