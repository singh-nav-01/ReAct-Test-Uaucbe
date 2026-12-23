namespace Petronas.Data.Migrations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity.Infrastructure.Annotations;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveSampleCrud_Attachment : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.SampleCrud", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.SampleCrud", "UpdatedById", "dbo.AspNetUsers");
            DropIndex("dbo.Attachments", new[] { "IsDeleted" });
            DropIndex("dbo.SampleCrud", new[] { "IsDeleted" });
            DropIndex("dbo.SampleCrud", new[] { "InsertedById" });
            DropIndex("dbo.SampleCrud", new[] { "UpdatedById" });
            DropTable("dbo.Attachments",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_Attachment_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.SampleCrud",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_SampleCrud_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.SampleCrud",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        TextBox = c.String(),
                        TextArea = c.String(),
                        DropdownList = c.String(),
                        CheckBox = c.Boolean(nullable: false),
                        RadioButton = c.Boolean(nullable: false),
                        RefNo = c.String(),
                        RichText = c.String(),
                        DateTimePicker = c.DateTime(),
                        PeoplePicker = c.Guid(),
                        SubmittedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        InsertedById = c.Guid(nullable: false),
                        InsertedAt = c.DateTime(nullable: false),
                        UpdatedById = c.Guid(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_SampleCrud_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Attachments",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        FileName = c.String(),
                        Extension = c.String(),
                        Mime = c.String(),
                        ContentFile = c.Binary(),
                        DocumentName = c.String(),
                        Meta = c.String(),
                        AttachmentType = c.String(),
                        DocumentType = c.String(),
                        DocumentUrl = c.String(),
                        ReferenceId = c.Guid(),
                        IsDeleTable = c.Boolean(nullable: false),
                        ReferenceType = c.String(),
                        IsDeleted = c.Boolean(nullable: false),
                        InsertedById = c.Guid(nullable: false),
                        InsertedAt = c.DateTime(nullable: false),
                        UpdatedById = c.Guid(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_Attachment_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);
            
            CreateIndex("dbo.SampleCrud", "UpdatedById");
            CreateIndex("dbo.SampleCrud", "InsertedById");
            CreateIndex("dbo.SampleCrud", "IsDeleted");
            CreateIndex("dbo.Attachments", "IsDeleted");
            AddForeignKey("dbo.SampleCrud", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.SampleCrud", "InsertedById", "dbo.AspNetUsers", "Id");
        }
    }
}
