namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class InitDB : DbMigration
    {
        public override void Up()
        {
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
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.AspNetUsers",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    FirstName = c.String(maxLength: 100),
                    LastName = c.String(maxLength: 100),
                    DisplayName = c.String(maxLength: 255),
                    LastLoginDate = c.DateTime(),
                    ThumbnailPhoto = c.Binary(),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                    CredentialSourceId = c.Guid(),
                    Email = c.String(maxLength: 256),
                    EmailConfirmed = c.Boolean(nullable: false),
                    PasswordHash = c.String(),
                    SecurityStamp = c.String(),
                    PhoneNumber = c.String(),
                    PhoneNumberConfirmed = c.Boolean(nullable: false),
                    TwoFactorEnabled = c.Boolean(nullable: false),
                    LockoutEndDateUtc = c.DateTime(),
                    LockoutEnabled = c.Boolean(nullable: false),
                    AccessFailedCount = c.Int(nullable: false),
                    UserName = c.String(nullable: false, maxLength: 256),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_ApplicationUser_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.CredentialSource", t => t.CredentialSourceId)
                .Index(t => t.CredentialSourceId)
                .Index(t => t.UserName, unique: true, name: "UserNameIndex");

            CreateTable(
                "dbo.AspNetUserClaims",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    UserId = c.Guid(nullable: false),
                    ClaimType = c.String(),
                    ClaimValue = c.String(),
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .Index(t => t.UserId);

            CreateTable(
                "dbo.CredentialSource",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    DomainName = c.String(),
                    UserName = c.String(),
                    Password = c.String(),
                    ConnectionString = c.String(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_CredentialSource_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.AspNetUserLogins",
                c => new
                {
                    LoginProvider = c.String(nullable: false, maxLength: 128),
                    ProviderKey = c.String(nullable: false, maxLength: 128),
                    UserId = c.Guid(nullable: false),
                })
                .PrimaryKey(t => new { t.LoginProvider, t.ProviderKey, t.UserId })
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .Index(t => t.UserId);

            CreateTable(
                "dbo.MDEnterpriseUserMapping",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    UserId = c.Guid(nullable: false),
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
                    { "DynamicFilter_MDEnterpriseUserMapping_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.MDEnterprise", t => t.MDEnterpriseId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .Index(t => t.UserId)
                .Index(t => t.MDEnterpriseId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.MDEnterprise",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    AcronymName = c.String(),
                    Order = c.Int(nullable: false),
                    Description = c.String(),
                    SHIELDValue = c.Int(),
                    EnterpriseParentId = c.Guid(),
                    EnterpriseTypeId = c.Guid(nullable: false),
                    CountryId = c.Guid(),
                    IsPerformanceReportRequired = c.Boolean(),
                    IsDomestic = c.Boolean(),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDEnterprise_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Country", t => t.CountryId)
                .ForeignKey("dbo.MDEnterprise", t => t.EnterpriseParentId)
                .ForeignKey("dbo.EnumerationItem", t => t.EnterpriseTypeId)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.EnterpriseParentId)
                .Index(t => t.EnterpriseTypeId)
                .Index(t => t.CountryId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.Country",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    Code = c.String(),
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
                    { "DynamicFilter_Country_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.EnumerationItem",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    Description = c.String(),
                    Sequence = c.String(),
                    EnumerationId = c.Guid(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_EnumerationItem_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Enumeration", t => t.EnumerationId)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.EnumerationId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.Enumeration",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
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
                    { "DynamicFilter_Enumeration_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.MDLocation",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    AcronymName = c.String(),
                    Description = c.String(),
                    Order = c.Int(nullable: false),
                    IsOnShore = c.Boolean(),
                    IsPerformanceReportRequired = c.Boolean(),
                    IntegratedLocationId = c.Guid(),
                    LocationParentId = c.Guid(),
                    LocationTypeId = c.Guid(nullable: false),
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
                    { "DynamicFilter_MDLocation_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.MDLocation", t => t.LocationParentId)
                .ForeignKey("dbo.EnumerationItem", t => t.LocationTypeId)
                .ForeignKey("dbo.MDEnterprise", t => t.MDEnterpriseId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.LocationParentId)
                .Index(t => t.LocationTypeId)
                .Index(t => t.MDEnterpriseId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.MDRoleGroupProperty",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    Description = c.String(),
                    RoleId = c.Guid(nullable: false),
                    MDEnterpriseId = c.Guid(),
                    MDLocationId = c.Guid(),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDRoleGroupProperty_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.MDEnterprise", t => t.MDEnterpriseId)
                .ForeignKey("dbo.MDLocation", t => t.MDLocationId)
                .ForeignKey("dbo.AspNetRoles", t => t.RoleId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.RoleId)
                .Index(t => t.MDEnterpriseId)
                .Index(t => t.MDLocationId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.AspNetRoles",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Description = c.String(),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                    Name = c.String(nullable: false, maxLength: 256),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_ApplicationRole_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById)
                .Index(t => t.Name, unique: true, name: "RoleNameIndex");

            CreateTable(
                "dbo.AspNetUserRoles",
                c => new
                {
                    UserId = c.Guid(nullable: false),
                    RoleId = c.Guid(nullable: false),
                })
                .PrimaryKey(t => new { t.UserId, t.RoleId })
                .ForeignKey("dbo.AspNetRoles", t => t.RoleId)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .Index(t => t.UserId)
                .Index(t => t.RoleId);

            CreateTable(
                "dbo.RoleGroupPropertyUserMapping",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    UserId = c.Guid(nullable: false),
                    RoleGroupPropertyId = c.Guid(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RoleGroupPropertyUserMapping_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.MDRoleGroupProperty", t => t.RoleGroupPropertyId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .Index(t => t.UserId)
                .Index(t => t.RoleGroupPropertyId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.AuditClient",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Secret = c.String(nullable: false),
                    Name = c.String(nullable: false, maxLength: 100),
                    ApplicationType = c.Int(nullable: false),
                    Active = c.Boolean(nullable: false),
                    RefreshTokenLifeTime = c.Int(nullable: false),
                    AllowedOrigin = c.String(maxLength: 100),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_AuditUser_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.CentralMonthlyReportData",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    CentralMonthlyReportDataTemplateId = c.Guid(nullable: false),
                    CentralMonthlyReportSubSectionId = c.Guid(nullable: false),
                    FieldName = c.String(nullable: false, maxLength: 256),
                    DisplayName = c.String(),
                    SequenceNo = c.Int(nullable: false),
                    DataType = c.String(maxLength: 256),
                    OnshoreValue = c.Decimal(precision: 18, scale: 2),
                    OffshoreValue = c.Decimal(precision: 18, scale: 2),
                    CentralMonthlyReportId = c.Guid(nullable: false),
                    HasAvailableTooltip = c.Boolean(),
                    HasDisplaySameRow = c.Boolean(),
                    Tooltip = c.String(),
                    OtherTooltip = c.String(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_CentralMonthlyReportData_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.CentralMonthlyReportSubSection", t => t.CentralMonthlyReportSubSectionId)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.CentralMonthlyReportSubSectionId)
                .Index(t => t.FieldName)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.CentralMonthlyReportSubSection",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    CentralMonthlyReportSubSectionTemplateId = c.Guid(nullable: false),
                    CentralMonthlyReportSectionId = c.Guid(nullable: false),
                    Name = c.String(nullable: false, maxLength: 256),
                    Description = c.String(),
                    IsManHours = c.Boolean(nullable: false),
                    SequenceNo = c.Int(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_CentralMonthlyReportSubSection_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.CentralMonthlyReportSection", t => t.CentralMonthlyReportSectionId)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.CentralMonthlyReportSectionId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.CentralMonthlyReportSection",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    CentralMonthlyReportSectionTemplateId = c.Guid(nullable: false),
                    CentralMonthlyReportId = c.Guid(nullable: false),
                    Name = c.String(nullable: false, maxLength: 256),
                    Description = c.String(),
                    SequenceNo = c.Int(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_CentralMonthlyReportSection_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.CentralMonthlyReport", t => t.CentralMonthlyReportId)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.CentralMonthlyReportId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.CentralMonthlyReport",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    ReportNo = c.String(nullable: false, maxLength: 256),
                    MdLocationId = c.Guid(nullable: false),
                    ReportingPeriodMonth = c.Int(nullable: false),
                    ReportingPeriodYear = c.Int(nullable: false),
                    Status = c.String(nullable: false, maxLength: 128),
                    WorkflowInstanceId = c.Guid(nullable: false),
                    MDEnterpriseId = c.Guid(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_CentralMonthlyReport_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.MDLocation", t => t.MdLocationId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.MdLocationId)
                .Index(t => t.ReportingPeriodMonth)
                .Index(t => t.ReportingPeriodYear)
                .Index(t => t.Status)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.CentralMonthlyReportMember",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    CentralMonthlyReportId = c.Guid(nullable: false),
                    CentralReportMemberId = c.Guid(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_CentralMonthlyReportMember_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.CentralMonthlyReport", t => t.CentralMonthlyReportId)
                .ForeignKey("dbo.CentralReportMember", t => t.CentralReportMemberId)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.CentralMonthlyReportId)
                .Index(t => t.CentralReportMemberId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.CentralReportMember",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(nullable: false, maxLength: 256),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_CentralReportMember_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.EmailQueue",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    EmailTemplate = c.String(),
                    ReceiverEmails = c.String(),
                    CCEmails = c.String(),
                    BCCEmails = c.String(),
                    EmailTitle = c.String(),
                    EmailContent = c.String(),
                    Attachments = c.String(),
                    IsBodyHtml = c.Boolean(nullable: false),
                    TrialCount = c.Int(nullable: false),
                    SendDateTime = c.DateTime(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_EmailQueue_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.EmailSent",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    EmailId = c.Guid(nullable: false),
                    SendDateTime = c.DateTime(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_EmailSent_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.EmailTemplate",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    Description = c.String(),
                    EmailSubject = c.String(),
                    EmailBody = c.String(),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_EmailTemplate_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.FacilityMonthlyReportData",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    FacilityMonthlyReportDataTemplateId = c.Guid(nullable: false),
                    FacilityMonthlyReportSubSectionId = c.Guid(nullable: false),
                    InternalName = c.String(nullable: false, maxLength: 256),
                    DisplayName = c.String(),
                    SequenceNo = c.Int(nullable: false),
                    DataType = c.String(maxLength: 256),
                    Value = c.Decimal(precision: 18, scale: 2),
                    SystemValue = c.Decimal(precision: 18, scale: 2),
                    HasDisplaySameRow = c.Boolean(),
                    MaxLength = c.Int(nullable: false),
                    IsRequired = c.Boolean(),
                    HasCompany = c.Boolean(),
                    HasContractor = c.Boolean(),
                    HasTotal = c.Boolean(),
                    HasSystemValue = c.Boolean(),
                    IsSystemValueLableField = c.Boolean(),
                    SystemValueWebService = c.String(),
                    IsReadyForReview = c.Boolean(),
                    IsReadyForApprove = c.Boolean(),
                    IsReverted = c.Boolean(),
                    DisplayInQuarterlyReport = c.String(maxLength: 256),
                    FacilityMonthlyReportId = c.Guid(nullable: false),
                    HasAvailableTooltip = c.Boolean(),
                    Tooltip = c.String(),
                    OtherTooltip = c.String(),
                    IsNotAvailable = c.Boolean(),
                    PIRemark = c.String(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportData_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.FacilityMonthlyReportSubSection", t => t.FacilityMonthlyReportSubSectionId)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.FacilityMonthlyReportSubSectionId)
                .Index(t => t.InternalName)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.FacilityMonthlyReportSubSection",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    FacilityMonthlyReportSectionId = c.Guid(nullable: false),
                    FacilityMonthlyReportSubSectionTemplateId = c.Guid(nullable: false),
                    Name = c.String(nullable: false, maxLength: 256),
                    Description = c.String(),
                    SequenceNo = c.Int(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportSubSection_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.FacilityMonthlyReportSection", t => t.FacilityMonthlyReportSectionId)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.FacilityMonthlyReportSectionId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.FacilityMonthlyReportSection",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    FacilityMonthlyReportId = c.Guid(nullable: false),
                    FacilityMonthlyReportSectionTemplateId = c.Guid(nullable: false),
                    Name = c.String(nullable: false, maxLength: 256),
                    Description = c.String(),
                    SequenceNo = c.Int(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportSection_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.FacilityMonthlyReport", t => t.FacilityMonthlyReportId)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.FacilityMonthlyReportId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.FacilityMonthlyReport",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    FacilityMonthlyReportTemplateId = c.Guid(nullable: false),
                    ReportNo = c.String(nullable: false, maxLength: 256),
                    LocationId = c.Guid(nullable: false),
                    ReportingPeriodMonth = c.Int(nullable: false),
                    ReportingPeriodYear = c.Int(nullable: false),
                    Status = c.String(nullable: false, maxLength: 128),
                    SubmitedBy = c.Guid(),
                    VerifiedBy = c.Guid(),
                    RevertedBy = c.Guid(),
                    WorkflowInstanceId = c.Guid(nullable: false),
                    IsOnshore = c.Boolean(nullable: false),
                    Remark = c.String(),
                    PsmRemark = c.String(),
                    MDEnterpriseId = c.Guid(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReport_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.MDLocation", t => t.LocationId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .ForeignKey("dbo.FacilityMonthlyReportTemplate", t => t.FacilityMonthlyReportTemplateId)
                .Index(t => t.FacilityMonthlyReportTemplateId)
                .Index(t => t.LocationId)
                .Index(t => t.ReportingPeriodMonth)
                .Index(t => t.ReportingPeriodYear)
                .Index(t => t.Status)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.FacilityMonthlyReportDataTemplate",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    FacilityMonthlyReportSubSectionTemplateId = c.Guid(nullable: false),
                    InternalName = c.String(nullable: false, maxLength: 256),
                    DisplayName = c.String(),
                    SequenceNo = c.Int(nullable: false),
                    DataType = c.String(maxLength: 256),
                    MaxLength = c.Int(nullable: false),
                    IsRequired = c.Boolean(),
                    HasCompany = c.Boolean(),
                    HasContractor = c.Boolean(),
                    HasTotal = c.Boolean(),
                    HasSystemValue = c.Boolean(),
                    HasDisplaySameRow = c.Boolean(),
                    IsSystemValueLableField = c.Boolean(),
                    SystemValueWebService = c.String(),
                    Tooltip = c.String(),
                    OtherTooltip = c.String(),
                    HasAvailableTooltip = c.Boolean(),
                    IsNotAvailable = c.Boolean(),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportDataTemplate_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.FacilityMonthlyReportSubSectionTemplate", t => t.FacilityMonthlyReportSubSectionTemplateId)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.FacilityMonthlyReportSubSectionTemplateId)
                .Index(t => t.InternalName)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.FacilityMonthlyReportSubSectionTemplate",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    FacilityMonthlyReportSectionTemplateId = c.Guid(nullable: false),
                    Name = c.String(nullable: false, maxLength: 256),
                    Description = c.String(),
                    SequenceNo = c.Int(nullable: false),
                    IsManHours = c.Boolean(),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportSubSectionTemplate_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.FacilityMonthlyReportSectionTemplate", t => t.FacilityMonthlyReportSectionTemplateId)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.FacilityMonthlyReportSectionTemplateId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.FacilityMonthlyReportSectionTemplate",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    FacilityMonthlyReportTemplateId = c.Guid(nullable: false),
                    Name = c.String(nullable: false, maxLength: 256),
                    Description = c.String(),
                    SequenceNo = c.Int(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportSectionTemplate_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.FacilityMonthlyReportTemplate", t => t.FacilityMonthlyReportTemplateId)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.FacilityMonthlyReportTemplateId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.FacilityMonthlyReportTemplate",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(nullable: false, maxLength: 256),
                    Description = c.String(),
                    Status = c.String(nullable: false, maxLength: 128),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportTemplate_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.Name)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.HistoryTracking",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    RecordId = c.Guid(nullable: false),
                    RecordType = c.String(nullable: false),
                    ObjectName = c.String(),
                    SubObjectName = c.String(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_HistoryTracking_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.HistoryTrackingValue",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    ColumnName = c.String(nullable: false),
                    OldValue = c.String(),
                    NewValue = c.String(),
                    Action = c.String(),
                    HistoryTrackingId = c.Guid(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_HistoryTrackingValue_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.HistoryTracking", t => t.HistoryTrackingId)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.HistoryTrackingId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.RCDMonthlyReportData",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    RCDMonthlyReportDataTemplateId = c.Guid(nullable: false),
                    RCDMonthlyReportSubSectionId = c.Guid(nullable: false),
                    InternalName = c.String(nullable: false, maxLength: 256),
                    DisplayName = c.String(),
                    SequenceNo = c.Int(nullable: false),
                    DataType = c.String(maxLength: 256),
                    OnshoreValue = c.Decimal(precision: 18, scale: 2),
                    OffshoreValue = c.Decimal(precision: 18, scale: 2),
                    OnshoreSystemValue = c.Decimal(precision: 18, scale: 2),
                    OffshoreSystemValue = c.Decimal(precision: 18, scale: 2),
                    MaxLength = c.Int(nullable: false),
                    IsRequired = c.Boolean(),
                    HasCompany = c.Boolean(),
                    HasContractor = c.Boolean(),
                    HasTotal = c.Boolean(),
                    HasSystemValue = c.Boolean(),
                    SystemValueWebService = c.String(),
                    IsReadyForApprove = c.Boolean(),
                    IsReverted = c.Boolean(),
                    IsReadyForReview = c.Boolean(),
                    RCDMonthlyReportId = c.Guid(nullable: false),
                    HasAvailableTooltip = c.Boolean(),
                    HasDisplaySameRow = c.Boolean(),
                    Tooltip = c.String(),
                    OtherTooltip = c.String(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RCDMonthlyReportData_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.RCDMonthlyReportSubSection", t => t.RCDMonthlyReportSubSectionId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.RCDMonthlyReportSubSectionId)
                .Index(t => t.InternalName)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.RCDMonthlyReportSubSection",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    RCDMonthlyReportSubSectionTemplateId = c.Guid(nullable: false),
                    RCDMonthlyReportSectionId = c.Guid(nullable: false),
                    Name = c.String(nullable: false, maxLength: 256),
                    Description = c.String(),
                    SequenceNo = c.Int(nullable: false),
                    IsManHours = c.Boolean(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RCDMonthlyReportSubSection_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.RCDMonthlyReportSection", t => t.RCDMonthlyReportSectionId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.RCDMonthlyReportSectionId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.RCDMonthlyReportSection",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    RCDMonthlyReportSectionTemplateId = c.Guid(nullable: false),
                    RCDMonthlyReportId = c.Guid(nullable: false),
                    Name = c.String(nullable: false, maxLength: 256),
                    Description = c.String(),
                    SequenceNo = c.Int(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RCDMonthlyReportSection_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.RCDMonthlyReport", t => t.RCDMonthlyReportId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.RCDMonthlyReportId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.RCDMonthlyReport",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    CentralReportMemberId = c.Guid(nullable: false),
                    ReportNo = c.String(nullable: false, maxLength: 256),
                    iHSEReferenceMonthlyNo = c.String(maxLength: 256),
                    iHSEReferenceQuarterlyNo = c.String(maxLength: 256),
                    LocationId = c.Guid(nullable: false),
                    ReportingPeriodMonth = c.Int(nullable: false),
                    ReportingPeriodYear = c.Int(nullable: false),
                    Status = c.String(nullable: false, maxLength: 128),
                    WorkflowInstanceId = c.Guid(nullable: false),
                    iHSEMonthlyId = c.String(maxLength: 256),
                    iHSEQuarterlyId = c.String(maxLength: 256),
                    IsMonthlyIntegrated = c.Boolean(),
                    IsQuarterlyIntegrated = c.Boolean(),
                    ApprovedBy = c.String(),
                    Remark = c.String(),
                    MDEnterpriseId = c.Guid(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RCDMonthlyReport_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.CentralReportMember", t => t.CentralReportMemberId)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.MDLocation", t => t.LocationId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.CentralReportMemberId)
                .Index(t => t.LocationId)
                .Index(t => t.ReportingPeriodMonth)
                .Index(t => t.ReportingPeriodYear)
                .Index(t => t.Status)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.RCDMonthlyReportLocation",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    LocationId = c.Guid(nullable: false),
                    FacilityMonthlyReportId = c.Guid(nullable: false),
                    RCDMonthlyReportId = c.Guid(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RCDMonthlyReportLocation_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.FacilityMonthlyReport", t => t.FacilityMonthlyReportId)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.RCDMonthlyReport", t => t.RCDMonthlyReportId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.FacilityMonthlyReportId)
                .Index(t => t.RCDMonthlyReportId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.RefreshToken",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Subject = c.String(nullable: false, maxLength: 50),
                    ClientId = c.String(nullable: false, maxLength: 50),
                    IssuedUtc = c.DateTime(nullable: false),
                    ExpiresUtc = c.DateTime(nullable: false),
                    ProtectedTicket = c.String(nullable: false),
                    RefreshTokenId = c.String(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RefreshToken_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.RegulatoryNonCompliance",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    FacilityMonthlyReportId = c.Guid(nullable: false),
                    IsFineorCompound = c.Boolean(nullable: false),
                    TypeofNonCompliance = c.String(),
                    TypeofNonComplianceOtherSpecify = c.String(maxLength: 256),
                    Description = c.String(),
                    Authority = c.String(),
                    AuthorityOtherSpecify = c.String(maxLength: 255),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RegulatoryNonCompliance_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.FacilityMonthlyReport", t => t.FacilityMonthlyReportId)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.FacilityMonthlyReportId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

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
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.WorkflowActor",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    WorkflowConfigurationId = c.Guid(nullable: false),
                    Name = c.String(maxLength: 255),
                    Description = c.String(),
                    RoleId = c.Guid(),
                    ParameterValue = c.String(maxLength: 255),
                    CustomImplementation = c.String(maxLength: 255),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowActor_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetRoles", t => t.RoleId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .ForeignKey("dbo.WorkflowConfiguration", t => t.WorkflowConfigurationId)
                .Index(t => t.WorkflowConfigurationId)
                .Index(t => t.RoleId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.WorkflowConfiguration",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(maxLength: 255),
                    Description = c.String(maxLength: 255),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowConfiguration_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.WorkflowControl",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    WorkflowConfigurationId = c.Guid(nullable: false),
                    Name = c.String(maxLength: 255),
                    Description = c.String(maxLength: 255),
                    Type = c.Int(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowControl_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .ForeignKey("dbo.WorkflowConfiguration", t => t.WorkflowConfigurationId)
                .Index(t => t.WorkflowConfigurationId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.WorkflowStateControl",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    WorkflowControlId = c.Guid(nullable: false),
                    WorkflowStateId = c.Guid(nullable: false),
                    AccessMode = c.Int(nullable: false),
                    CustomImplementation = c.String(maxLength: 255),
                    Order = c.Int(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowStateControl_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .ForeignKey("dbo.WorkflowControl", t => t.WorkflowControlId)
                .ForeignKey("dbo.WorkflowState", t => t.WorkflowStateId)
                .Index(t => t.WorkflowControlId)
                .Index(t => t.WorkflowStateId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.WorkflowState",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    WorkflowConfigurationId = c.Guid(nullable: false),
                    InternalName = c.String(maxLength: 255),
                    DisplayName = c.String(maxLength: 255),
                    Order = c.Int(nullable: false),
                    IsBegin = c.Boolean(nullable: false),
                    CustomImplementation = c.String(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowState_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .ForeignKey("dbo.WorkflowConfiguration", t => t.WorkflowConfigurationId)
                .Index(t => t.WorkflowConfigurationId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.WorkflowInstance",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    RecordId = c.Guid(nullable: false),
                    WorkflowStateId = c.Guid(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowInstance_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .ForeignKey("dbo.WorkflowState", t => t.WorkflowStateId)
                .Index(t => t.WorkflowStateId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.WorkflowStateCommand",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    InternalName = c.String(maxLength: 255),
                    DisplayName = c.String(maxLength: 255),
                    Description = c.String(maxLength: 255),
                    Order = c.Int(nullable: false),
                    VisibilityCustomScriptFunction = c.String(maxLength: 255),
                    NextStateId = c.Guid(nullable: false),
                    ActionCustomScriptFunction = c.String(maxLength: 255),
                    WorkflowTaskAction = c.Int(nullable: false),
                    CustomImplementation = c.String(),
                    WorkflowStateId = c.Guid(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowStateCommand_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.WorkflowState", t => t.NextStateId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .ForeignKey("dbo.WorkflowState", t => t.WorkflowStateId)
                .Index(t => t.NextStateId)
                .Index(t => t.WorkflowStateId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.WorkflowStateCommandAuthorize",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    WorkflowStateCommandId = c.Guid(nullable: false),
                    WorkflowActorId = c.Guid(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowStateCommandAuthorize_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .ForeignKey("dbo.WorkflowActor", t => t.WorkflowActorId)
                .ForeignKey("dbo.WorkflowStateCommand", t => t.WorkflowStateCommandId)
                .Index(t => t.WorkflowStateCommandId)
                .Index(t => t.WorkflowActorId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.WorkflowStateEmail",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(maxLength: 255),
                    Description = c.String(maxLength: 255),
                    Subject = c.String(maxLength: 255),
                    Body = c.String(),
                    CustomImplementation = c.String(maxLength: 255),
                    EmailTemplateId = c.Guid(),
                    WorkflowStateId = c.Guid(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowStateEmail_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.EmailTemplate", t => t.EmailTemplateId)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .ForeignKey("dbo.WorkflowState", t => t.WorkflowStateId)
                .Index(t => t.EmailTemplateId)
                .Index(t => t.WorkflowStateId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.WorkflowStateEmailAuthorize",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    WorkflowStateEmailId = c.Guid(nullable: false),
                    WorkflowActorId = c.Guid(nullable: false),
                    Type = c.Int(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowStateEmailAuthorize_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .ForeignKey("dbo.WorkflowActor", t => t.WorkflowActorId)
                .ForeignKey("dbo.WorkflowStateEmail", t => t.WorkflowStateEmailId)
                .Index(t => t.WorkflowStateEmailId)
                .Index(t => t.WorkflowActorId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.WorkflowStateTask",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(maxLength: 255),
                    Description = c.String(maxLength: 255),
                    UrlForDetail = c.String(maxLength: 255),
                    RequiredAction = c.String(maxLength: 255),
                    CustomImplementation = c.String(maxLength: 255),
                    WorkflowStateId = c.Guid(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowStateTask_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .ForeignKey("dbo.WorkflowState", t => t.WorkflowStateId)
                .Index(t => t.WorkflowStateId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.WorkflowStateTaskAuthorize",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    WorkflowStateTaskId = c.Guid(nullable: false),
                    WorkflowActorId = c.Guid(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowStateTaskAuthorize_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .ForeignKey("dbo.WorkflowActor", t => t.WorkflowActorId)
                .ForeignKey("dbo.WorkflowStateTask", t => t.WorkflowStateTaskId)
                .Index(t => t.WorkflowStateTaskId)
                .Index(t => t.WorkflowActorId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.WorkflowStateControlAuthorize",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    WorkflowStateControlId = c.Guid(nullable: false),
                    WorkflowActorId = c.Guid(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowStateControlAuthorize_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .ForeignKey("dbo.WorkflowActor", t => t.WorkflowActorId)
                .ForeignKey("dbo.WorkflowStateControl", t => t.WorkflowStateControlId)
                .Index(t => t.WorkflowStateControlId)
                .Index(t => t.WorkflowActorId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.WorkflowParameter",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    WorkflowConfigurationId = c.Guid(nullable: false),
                    Name = c.String(maxLength: 255),
                    Description = c.String(maxLength: 255),
                    CustomImplementation = c.String(maxLength: 255),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowParameter_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .ForeignKey("dbo.WorkflowConfiguration", t => t.WorkflowConfigurationId)
                .Index(t => t.WorkflowConfigurationId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.WorkflowHistory",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    RecordId = c.Guid(nullable: false),
                    CommandExecuted = c.String(),
                    FromState = c.String(),
                    ToState = c.String(),
                    Remark = c.String(),
                    WorkflowName = c.String(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowHistory_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.WorkflowTaskViewAuthorize",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    WorkflowTaskViewId = c.Guid(nullable: false),
                    UserId = c.Guid(),
                    RoleId = c.Guid(),
                    IsSendToRole = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowTaskViewAuthorize_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetRoles", t => t.RoleId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .ForeignKey("dbo.WorkflowTaskView", t => t.WorkflowTaskViewId)
                .Index(t => t.WorkflowTaskViewId)
                .Index(t => t.UserId)
                .Index(t => t.RoleId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.WorkflowTaskView",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    TaskInternalName = c.String(),
                    ViewedRecordId = c.Guid(nullable: false),
                    RecordId = c.Guid(nullable: false),
                    Url = c.String(),
                    RequireAction = c.String(),
                    Title = c.String(),
                    From = c.String(),
                    RecordStatus = c.String(),
                    ReferenceNo = c.String(),
                    DueDate = c.DateTime(),
                    Status = c.String(),
                    MDEnterpriseId = c.Guid(nullable: false),
                    WorkflowName = c.String(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowTaskView_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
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
            DropForeignKey("dbo.WorkflowTaskViewAuthorize", "WorkflowTaskViewId", "dbo.WorkflowTaskView");
            DropForeignKey("dbo.WorkflowTaskView", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowTaskView", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowTaskViewAuthorize", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowTaskViewAuthorize", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowTaskViewAuthorize", "RoleId", "dbo.AspNetRoles");
            DropForeignKey("dbo.WorkflowTaskViewAuthorize", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowHistory", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowHistory", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowParameter", "WorkflowConfigurationId", "dbo.WorkflowConfiguration");
            DropForeignKey("dbo.WorkflowParameter", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowParameter", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowStateControlAuthorize", "WorkflowStateControlId", "dbo.WorkflowStateControl");
            DropForeignKey("dbo.WorkflowStateControlAuthorize", "WorkflowActorId", "dbo.WorkflowActor");
            DropForeignKey("dbo.WorkflowStateControlAuthorize", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowStateControlAuthorize", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowStateTaskAuthorize", "WorkflowStateTaskId", "dbo.WorkflowStateTask");
            DropForeignKey("dbo.WorkflowStateTaskAuthorize", "WorkflowActorId", "dbo.WorkflowActor");
            DropForeignKey("dbo.WorkflowStateTaskAuthorize", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowStateTaskAuthorize", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowStateTask", "WorkflowStateId", "dbo.WorkflowState");
            DropForeignKey("dbo.WorkflowStateTask", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowStateTask", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowStateEmailAuthorize", "WorkflowStateEmailId", "dbo.WorkflowStateEmail");
            DropForeignKey("dbo.WorkflowStateEmailAuthorize", "WorkflowActorId", "dbo.WorkflowActor");
            DropForeignKey("dbo.WorkflowStateEmailAuthorize", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowStateEmailAuthorize", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowStateEmail", "WorkflowStateId", "dbo.WorkflowState");
            DropForeignKey("dbo.WorkflowStateEmail", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowStateEmail", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowStateEmail", "EmailTemplateId", "dbo.EmailTemplate");
            DropForeignKey("dbo.WorkflowStateControl", "WorkflowStateId", "dbo.WorkflowState");
            DropForeignKey("dbo.WorkflowStateCommandAuthorize", "WorkflowStateCommandId", "dbo.WorkflowStateCommand");
            DropForeignKey("dbo.WorkflowStateCommandAuthorize", "WorkflowActorId", "dbo.WorkflowActor");
            DropForeignKey("dbo.WorkflowStateCommandAuthorize", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowStateCommandAuthorize", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowStateCommand", "WorkflowStateId", "dbo.WorkflowState");
            DropForeignKey("dbo.WorkflowStateCommand", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowStateCommand", "NextStateId", "dbo.WorkflowState");
            DropForeignKey("dbo.WorkflowStateCommand", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowInstance", "WorkflowStateId", "dbo.WorkflowState");
            DropForeignKey("dbo.WorkflowInstance", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowInstance", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowState", "WorkflowConfigurationId", "dbo.WorkflowConfiguration");
            DropForeignKey("dbo.WorkflowState", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowState", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowStateControl", "WorkflowControlId", "dbo.WorkflowControl");
            DropForeignKey("dbo.WorkflowStateControl", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowStateControl", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowControl", "WorkflowConfigurationId", "dbo.WorkflowConfiguration");
            DropForeignKey("dbo.WorkflowControl", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowControl", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowActor", "WorkflowConfigurationId", "dbo.WorkflowConfiguration");
            DropForeignKey("dbo.WorkflowConfiguration", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowConfiguration", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowActor", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.WorkflowActor", "RoleId", "dbo.AspNetRoles");
            DropForeignKey("dbo.WorkflowActor", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.SampleCrud", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.SampleCrud", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RegulatoryNonCompliance", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RegulatoryNonCompliance", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RegulatoryNonCompliance", "FacilityMonthlyReportId", "dbo.FacilityMonthlyReport");
            DropForeignKey("dbo.RefreshToken", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RefreshToken", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RCDMonthlyReportData", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RCDMonthlyReportSubSection", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RCDMonthlyReportSection", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RCDMonthlyReportSubSection", "RCDMonthlyReportSectionId", "dbo.RCDMonthlyReportSection");
            DropForeignKey("dbo.RCDMonthlyReport", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RCDMonthlyReportSection", "RCDMonthlyReportId", "dbo.RCDMonthlyReport");
            DropForeignKey("dbo.RCDMonthlyReportLocation", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RCDMonthlyReportLocation", "RCDMonthlyReportId", "dbo.RCDMonthlyReport");
            DropForeignKey("dbo.RCDMonthlyReportLocation", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RCDMonthlyReportLocation", "FacilityMonthlyReportId", "dbo.FacilityMonthlyReport");
            DropForeignKey("dbo.RCDMonthlyReport", "LocationId", "dbo.MDLocation");
            DropForeignKey("dbo.RCDMonthlyReport", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RCDMonthlyReport", "CentralReportMemberId", "dbo.CentralReportMember");
            DropForeignKey("dbo.RCDMonthlyReportSection", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RCDMonthlyReportData", "RCDMonthlyReportSubSectionId", "dbo.RCDMonthlyReportSubSection");
            DropForeignKey("dbo.RCDMonthlyReportSubSection", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RCDMonthlyReportData", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.HistoryTracking", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.HistoryTracking", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.HistoryTrackingValue", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.HistoryTrackingValue", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.HistoryTrackingValue", "HistoryTrackingId", "dbo.HistoryTracking");
            DropForeignKey("dbo.FacilityMonthlyReportDataTemplate", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportDataTemplate", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportSubSectionTemplate", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportSubSectionTemplate", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportSectionTemplate", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportSectionTemplate", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportTemplate", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportTemplate", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportSectionTemplate", "FacilityMonthlyReportTemplateId", "dbo.FacilityMonthlyReportTemplate");
            DropForeignKey("dbo.FacilityMonthlyReport", "FacilityMonthlyReportTemplateId", "dbo.FacilityMonthlyReportTemplate");
            DropForeignKey("dbo.FacilityMonthlyReportSubSectionTemplate", "FacilityMonthlyReportSectionTemplateId", "dbo.FacilityMonthlyReportSectionTemplate");
            DropForeignKey("dbo.FacilityMonthlyReportDataTemplate", "FacilityMonthlyReportSubSectionTemplateId", "dbo.FacilityMonthlyReportSubSectionTemplate");
            DropForeignKey("dbo.FacilityMonthlyReportData", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportData", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportSubSection", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportSubSection", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportSection", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportSection", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportSubSection", "FacilityMonthlyReportSectionId", "dbo.FacilityMonthlyReportSection");
            DropForeignKey("dbo.FacilityMonthlyReport", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReport", "LocationId", "dbo.MDLocation");
            DropForeignKey("dbo.FacilityMonthlyReport", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportSection", "FacilityMonthlyReportId", "dbo.FacilityMonthlyReport");
            DropForeignKey("dbo.FacilityMonthlyReportData", "FacilityMonthlyReportSubSectionId", "dbo.FacilityMonthlyReportSubSection");
            DropForeignKey("dbo.EmailTemplate", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.EmailTemplate", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.EmailSent", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.EmailSent", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.EmailQueue", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.EmailQueue", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.CentralMonthlyReportData", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.CentralMonthlyReportData", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.CentralMonthlyReportSubSection", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.CentralMonthlyReportSubSection", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.CentralMonthlyReportSection", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.CentralMonthlyReportSection", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.CentralMonthlyReportSubSection", "CentralMonthlyReportSectionId", "dbo.CentralMonthlyReportSection");
            DropForeignKey("dbo.CentralMonthlyReport", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.CentralMonthlyReport", "MdLocationId", "dbo.MDLocation");
            DropForeignKey("dbo.CentralMonthlyReport", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.CentralMonthlyReportSection", "CentralMonthlyReportId", "dbo.CentralMonthlyReport");
            DropForeignKey("dbo.CentralMonthlyReportMember", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.CentralMonthlyReportMember", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.CentralReportMember", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.CentralReportMember", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.CentralMonthlyReportMember", "CentralReportMemberId", "dbo.CentralReportMember");
            DropForeignKey("dbo.CentralMonthlyReportMember", "CentralMonthlyReportId", "dbo.CentralMonthlyReport");
            DropForeignKey("dbo.CentralMonthlyReportData", "CentralMonthlyReportSubSectionId", "dbo.CentralMonthlyReportSubSection");
            DropForeignKey("dbo.AuditClient", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.AuditClient", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.Attachments", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.Attachments", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDEnterpriseUserMapping", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDEnterpriseUserMapping", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDEnterprise", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDLocation", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDRoleGroupProperty", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RoleGroupPropertyUserMapping", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.RoleGroupPropertyUserMapping", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RoleGroupPropertyUserMapping", "RoleGroupPropertyId", "dbo.MDRoleGroupProperty");
            DropForeignKey("dbo.RoleGroupPropertyUserMapping", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserRoles", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserRoles", "RoleId", "dbo.AspNetRoles");
            DropForeignKey("dbo.AspNetRoles", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDRoleGroupProperty", "RoleId", "dbo.AspNetRoles");
            DropForeignKey("dbo.AspNetRoles", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDRoleGroupProperty", "MDLocationId", "dbo.MDLocation");
            DropForeignKey("dbo.MDRoleGroupProperty", "MDEnterpriseId", "dbo.MDEnterprise");
            DropForeignKey("dbo.MDRoleGroupProperty", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDLocation", "MDEnterpriseId", "dbo.MDEnterprise");
            DropForeignKey("dbo.MDLocation", "LocationTypeId", "dbo.EnumerationItem");
            DropForeignKey("dbo.MDLocation", "LocationParentId", "dbo.MDLocation");
            DropForeignKey("dbo.MDLocation", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDEnterpriseUserMapping", "MDEnterpriseId", "dbo.MDEnterprise");
            DropForeignKey("dbo.MDEnterprise", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDEnterprise", "EnterpriseTypeId", "dbo.EnumerationItem");
            DropForeignKey("dbo.EnumerationItem", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.EnumerationItem", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.Enumeration", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.Enumeration", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.EnumerationItem", "EnumerationId", "dbo.Enumeration");
            DropForeignKey("dbo.MDEnterprise", "EnterpriseParentId", "dbo.MDEnterprise");
            DropForeignKey("dbo.MDEnterprise", "CountryId", "dbo.Country");
            DropForeignKey("dbo.Country", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.Country", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDEnterpriseUserMapping", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserLogins", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUsers", "CredentialSourceId", "dbo.CredentialSource");
            DropForeignKey("dbo.CredentialSource", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.CredentialSource", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserClaims", "UserId", "dbo.AspNetUsers");
            DropIndex("dbo.WorkflowTaskView", new[] { "UpdatedById" });
            DropIndex("dbo.WorkflowTaskView", new[] { "InsertedById" });
            DropIndex("dbo.WorkflowTaskView", new[] { "IsDeleted" });
            DropIndex("dbo.WorkflowTaskViewAuthorize", new[] { "UpdatedById" });
            DropIndex("dbo.WorkflowTaskViewAuthorize", new[] { "InsertedById" });
            DropIndex("dbo.WorkflowTaskViewAuthorize", new[] { "IsDeleted" });
            DropIndex("dbo.WorkflowTaskViewAuthorize", new[] { "RoleId" });
            DropIndex("dbo.WorkflowTaskViewAuthorize", new[] { "UserId" });
            DropIndex("dbo.WorkflowTaskViewAuthorize", new[] { "WorkflowTaskViewId" });
            DropIndex("dbo.WorkflowHistory", new[] { "UpdatedById" });
            DropIndex("dbo.WorkflowHistory", new[] { "InsertedById" });
            DropIndex("dbo.WorkflowHistory", new[] { "IsDeleted" });
            DropIndex("dbo.WorkflowParameter", new[] { "UpdatedById" });
            DropIndex("dbo.WorkflowParameter", new[] { "InsertedById" });
            DropIndex("dbo.WorkflowParameter", new[] { "IsDeleted" });
            DropIndex("dbo.WorkflowParameter", new[] { "WorkflowConfigurationId" });
            DropIndex("dbo.WorkflowStateControlAuthorize", new[] { "UpdatedById" });
            DropIndex("dbo.WorkflowStateControlAuthorize", new[] { "InsertedById" });
            DropIndex("dbo.WorkflowStateControlAuthorize", new[] { "IsDeleted" });
            DropIndex("dbo.WorkflowStateControlAuthorize", new[] { "WorkflowActorId" });
            DropIndex("dbo.WorkflowStateControlAuthorize", new[] { "WorkflowStateControlId" });
            DropIndex("dbo.WorkflowStateTaskAuthorize", new[] { "UpdatedById" });
            DropIndex("dbo.WorkflowStateTaskAuthorize", new[] { "InsertedById" });
            DropIndex("dbo.WorkflowStateTaskAuthorize", new[] { "IsDeleted" });
            DropIndex("dbo.WorkflowStateTaskAuthorize", new[] { "WorkflowActorId" });
            DropIndex("dbo.WorkflowStateTaskAuthorize", new[] { "WorkflowStateTaskId" });
            DropIndex("dbo.WorkflowStateTask", new[] { "UpdatedById" });
            DropIndex("dbo.WorkflowStateTask", new[] { "InsertedById" });
            DropIndex("dbo.WorkflowStateTask", new[] { "IsDeleted" });
            DropIndex("dbo.WorkflowStateTask", new[] { "WorkflowStateId" });
            DropIndex("dbo.WorkflowStateEmailAuthorize", new[] { "UpdatedById" });
            DropIndex("dbo.WorkflowStateEmailAuthorize", new[] { "InsertedById" });
            DropIndex("dbo.WorkflowStateEmailAuthorize", new[] { "IsDeleted" });
            DropIndex("dbo.WorkflowStateEmailAuthorize", new[] { "WorkflowActorId" });
            DropIndex("dbo.WorkflowStateEmailAuthorize", new[] { "WorkflowStateEmailId" });
            DropIndex("dbo.WorkflowStateEmail", new[] { "UpdatedById" });
            DropIndex("dbo.WorkflowStateEmail", new[] { "InsertedById" });
            DropIndex("dbo.WorkflowStateEmail", new[] { "IsDeleted" });
            DropIndex("dbo.WorkflowStateEmail", new[] { "WorkflowStateId" });
            DropIndex("dbo.WorkflowStateEmail", new[] { "EmailTemplateId" });
            DropIndex("dbo.WorkflowStateCommandAuthorize", new[] { "UpdatedById" });
            DropIndex("dbo.WorkflowStateCommandAuthorize", new[] { "InsertedById" });
            DropIndex("dbo.WorkflowStateCommandAuthorize", new[] { "IsDeleted" });
            DropIndex("dbo.WorkflowStateCommandAuthorize", new[] { "WorkflowActorId" });
            DropIndex("dbo.WorkflowStateCommandAuthorize", new[] { "WorkflowStateCommandId" });
            DropIndex("dbo.WorkflowStateCommand", new[] { "UpdatedById" });
            DropIndex("dbo.WorkflowStateCommand", new[] { "InsertedById" });
            DropIndex("dbo.WorkflowStateCommand", new[] { "IsDeleted" });
            DropIndex("dbo.WorkflowStateCommand", new[] { "WorkflowStateId" });
            DropIndex("dbo.WorkflowStateCommand", new[] { "NextStateId" });
            DropIndex("dbo.WorkflowInstance", new[] { "UpdatedById" });
            DropIndex("dbo.WorkflowInstance", new[] { "InsertedById" });
            DropIndex("dbo.WorkflowInstance", new[] { "IsDeleted" });
            DropIndex("dbo.WorkflowInstance", new[] { "WorkflowStateId" });
            DropIndex("dbo.WorkflowState", new[] { "UpdatedById" });
            DropIndex("dbo.WorkflowState", new[] { "InsertedById" });
            DropIndex("dbo.WorkflowState", new[] { "IsDeleted" });
            DropIndex("dbo.WorkflowState", new[] { "WorkflowConfigurationId" });
            DropIndex("dbo.WorkflowStateControl", new[] { "UpdatedById" });
            DropIndex("dbo.WorkflowStateControl", new[] { "InsertedById" });
            DropIndex("dbo.WorkflowStateControl", new[] { "IsDeleted" });
            DropIndex("dbo.WorkflowStateControl", new[] { "WorkflowStateId" });
            DropIndex("dbo.WorkflowStateControl", new[] { "WorkflowControlId" });
            DropIndex("dbo.WorkflowControl", new[] { "UpdatedById" });
            DropIndex("dbo.WorkflowControl", new[] { "InsertedById" });
            DropIndex("dbo.WorkflowControl", new[] { "IsDeleted" });
            DropIndex("dbo.WorkflowControl", new[] { "WorkflowConfigurationId" });
            DropIndex("dbo.WorkflowConfiguration", new[] { "UpdatedById" });
            DropIndex("dbo.WorkflowConfiguration", new[] { "InsertedById" });
            DropIndex("dbo.WorkflowConfiguration", new[] { "IsDeleted" });
            DropIndex("dbo.WorkflowActor", new[] { "UpdatedById" });
            DropIndex("dbo.WorkflowActor", new[] { "InsertedById" });
            DropIndex("dbo.WorkflowActor", new[] { "IsDeleted" });
            DropIndex("dbo.WorkflowActor", new[] { "RoleId" });
            DropIndex("dbo.WorkflowActor", new[] { "WorkflowConfigurationId" });
            DropIndex("dbo.SampleCrud", new[] { "UpdatedById" });
            DropIndex("dbo.SampleCrud", new[] { "InsertedById" });
            DropIndex("dbo.SampleCrud", new[] { "IsDeleted" });
            DropIndex("dbo.RegulatoryNonCompliance", new[] { "UpdatedById" });
            DropIndex("dbo.RegulatoryNonCompliance", new[] { "InsertedById" });
            DropIndex("dbo.RegulatoryNonCompliance", new[] { "IsDeleted" });
            DropIndex("dbo.RegulatoryNonCompliance", new[] { "FacilityMonthlyReportId" });
            DropIndex("dbo.RefreshToken", new[] { "UpdatedById" });
            DropIndex("dbo.RefreshToken", new[] { "InsertedById" });
            DropIndex("dbo.RefreshToken", new[] { "IsDeleted" });
            DropIndex("dbo.RCDMonthlyReportLocation", new[] { "UpdatedById" });
            DropIndex("dbo.RCDMonthlyReportLocation", new[] { "InsertedById" });
            DropIndex("dbo.RCDMonthlyReportLocation", new[] { "IsDeleted" });
            DropIndex("dbo.RCDMonthlyReportLocation", new[] { "RCDMonthlyReportId" });
            DropIndex("dbo.RCDMonthlyReportLocation", new[] { "FacilityMonthlyReportId" });
            DropIndex("dbo.RCDMonthlyReport", new[] { "UpdatedById" });
            DropIndex("dbo.RCDMonthlyReport", new[] { "InsertedById" });
            DropIndex("dbo.RCDMonthlyReport", new[] { "IsDeleted" });
            DropIndex("dbo.RCDMonthlyReport", new[] { "Status" });
            DropIndex("dbo.RCDMonthlyReport", new[] { "ReportingPeriodYear" });
            DropIndex("dbo.RCDMonthlyReport", new[] { "ReportingPeriodMonth" });
            DropIndex("dbo.RCDMonthlyReport", new[] { "LocationId" });
            DropIndex("dbo.RCDMonthlyReport", new[] { "CentralReportMemberId" });
            DropIndex("dbo.RCDMonthlyReportSection", new[] { "UpdatedById" });
            DropIndex("dbo.RCDMonthlyReportSection", new[] { "InsertedById" });
            DropIndex("dbo.RCDMonthlyReportSection", new[] { "IsDeleted" });
            DropIndex("dbo.RCDMonthlyReportSection", new[] { "RCDMonthlyReportId" });
            DropIndex("dbo.RCDMonthlyReportSubSection", new[] { "UpdatedById" });
            DropIndex("dbo.RCDMonthlyReportSubSection", new[] { "InsertedById" });
            DropIndex("dbo.RCDMonthlyReportSubSection", new[] { "IsDeleted" });
            DropIndex("dbo.RCDMonthlyReportSubSection", new[] { "RCDMonthlyReportSectionId" });
            DropIndex("dbo.RCDMonthlyReportData", new[] { "UpdatedById" });
            DropIndex("dbo.RCDMonthlyReportData", new[] { "InsertedById" });
            DropIndex("dbo.RCDMonthlyReportData", new[] { "IsDeleted" });
            DropIndex("dbo.RCDMonthlyReportData", new[] { "InternalName" });
            DropIndex("dbo.RCDMonthlyReportData", new[] { "RCDMonthlyReportSubSectionId" });
            DropIndex("dbo.HistoryTrackingValue", new[] { "UpdatedById" });
            DropIndex("dbo.HistoryTrackingValue", new[] { "InsertedById" });
            DropIndex("dbo.HistoryTrackingValue", new[] { "IsDeleted" });
            DropIndex("dbo.HistoryTrackingValue", new[] { "HistoryTrackingId" });
            DropIndex("dbo.HistoryTracking", new[] { "UpdatedById" });
            DropIndex("dbo.HistoryTracking", new[] { "InsertedById" });
            DropIndex("dbo.HistoryTracking", new[] { "IsDeleted" });
            DropIndex("dbo.FacilityMonthlyReportTemplate", new[] { "UpdatedById" });
            DropIndex("dbo.FacilityMonthlyReportTemplate", new[] { "InsertedById" });
            DropIndex("dbo.FacilityMonthlyReportTemplate", new[] { "IsDeleted" });
            DropIndex("dbo.FacilityMonthlyReportTemplate", new[] { "Name" });
            DropIndex("dbo.FacilityMonthlyReportSectionTemplate", new[] { "UpdatedById" });
            DropIndex("dbo.FacilityMonthlyReportSectionTemplate", new[] { "InsertedById" });
            DropIndex("dbo.FacilityMonthlyReportSectionTemplate", new[] { "IsDeleted" });
            DropIndex("dbo.FacilityMonthlyReportSectionTemplate", new[] { "FacilityMonthlyReportTemplateId" });
            DropIndex("dbo.FacilityMonthlyReportSubSectionTemplate", new[] { "UpdatedById" });
            DropIndex("dbo.FacilityMonthlyReportSubSectionTemplate", new[] { "InsertedById" });
            DropIndex("dbo.FacilityMonthlyReportSubSectionTemplate", new[] { "IsDeleted" });
            DropIndex("dbo.FacilityMonthlyReportSubSectionTemplate", new[] { "FacilityMonthlyReportSectionTemplateId" });
            DropIndex("dbo.FacilityMonthlyReportDataTemplate", new[] { "UpdatedById" });
            DropIndex("dbo.FacilityMonthlyReportDataTemplate", new[] { "InsertedById" });
            DropIndex("dbo.FacilityMonthlyReportDataTemplate", new[] { "IsDeleted" });
            DropIndex("dbo.FacilityMonthlyReportDataTemplate", new[] { "InternalName" });
            DropIndex("dbo.FacilityMonthlyReportDataTemplate", new[] { "FacilityMonthlyReportSubSectionTemplateId" });
            DropIndex("dbo.FacilityMonthlyReport", new[] { "UpdatedById" });
            DropIndex("dbo.FacilityMonthlyReport", new[] { "InsertedById" });
            DropIndex("dbo.FacilityMonthlyReport", new[] { "IsDeleted" });
            DropIndex("dbo.FacilityMonthlyReport", new[] { "Status" });
            DropIndex("dbo.FacilityMonthlyReport", new[] { "ReportingPeriodYear" });
            DropIndex("dbo.FacilityMonthlyReport", new[] { "ReportingPeriodMonth" });
            DropIndex("dbo.FacilityMonthlyReport", new[] { "LocationId" });
            DropIndex("dbo.FacilityMonthlyReport", new[] { "FacilityMonthlyReportTemplateId" });
            DropIndex("dbo.FacilityMonthlyReportSection", new[] { "UpdatedById" });
            DropIndex("dbo.FacilityMonthlyReportSection", new[] { "InsertedById" });
            DropIndex("dbo.FacilityMonthlyReportSection", new[] { "IsDeleted" });
            DropIndex("dbo.FacilityMonthlyReportSection", new[] { "FacilityMonthlyReportId" });
            DropIndex("dbo.FacilityMonthlyReportSubSection", new[] { "UpdatedById" });
            DropIndex("dbo.FacilityMonthlyReportSubSection", new[] { "InsertedById" });
            DropIndex("dbo.FacilityMonthlyReportSubSection", new[] { "IsDeleted" });
            DropIndex("dbo.FacilityMonthlyReportSubSection", new[] { "FacilityMonthlyReportSectionId" });
            DropIndex("dbo.FacilityMonthlyReportData", new[] { "UpdatedById" });
            DropIndex("dbo.FacilityMonthlyReportData", new[] { "InsertedById" });
            DropIndex("dbo.FacilityMonthlyReportData", new[] { "IsDeleted" });
            DropIndex("dbo.FacilityMonthlyReportData", new[] { "InternalName" });
            DropIndex("dbo.FacilityMonthlyReportData", new[] { "FacilityMonthlyReportSubSectionId" });
            DropIndex("dbo.EmailTemplate", new[] { "UpdatedById" });
            DropIndex("dbo.EmailTemplate", new[] { "InsertedById" });
            DropIndex("dbo.EmailTemplate", new[] { "IsDeleted" });
            DropIndex("dbo.EmailSent", new[] { "UpdatedById" });
            DropIndex("dbo.EmailSent", new[] { "InsertedById" });
            DropIndex("dbo.EmailSent", new[] { "IsDeleted" });
            DropIndex("dbo.EmailQueue", new[] { "UpdatedById" });
            DropIndex("dbo.EmailQueue", new[] { "InsertedById" });
            DropIndex("dbo.EmailQueue", new[] { "IsDeleted" });
            DropIndex("dbo.CentralReportMember", new[] { "UpdatedById" });
            DropIndex("dbo.CentralReportMember", new[] { "InsertedById" });
            DropIndex("dbo.CentralReportMember", new[] { "IsDeleted" });
            DropIndex("dbo.CentralMonthlyReportMember", new[] { "UpdatedById" });
            DropIndex("dbo.CentralMonthlyReportMember", new[] { "InsertedById" });
            DropIndex("dbo.CentralMonthlyReportMember", new[] { "IsDeleted" });
            DropIndex("dbo.CentralMonthlyReportMember", new[] { "CentralReportMemberId" });
            DropIndex("dbo.CentralMonthlyReportMember", new[] { "CentralMonthlyReportId" });
            DropIndex("dbo.CentralMonthlyReport", new[] { "UpdatedById" });
            DropIndex("dbo.CentralMonthlyReport", new[] { "InsertedById" });
            DropIndex("dbo.CentralMonthlyReport", new[] { "IsDeleted" });
            DropIndex("dbo.CentralMonthlyReport", new[] { "Status" });
            DropIndex("dbo.CentralMonthlyReport", new[] { "ReportingPeriodYear" });
            DropIndex("dbo.CentralMonthlyReport", new[] { "ReportingPeriodMonth" });
            DropIndex("dbo.CentralMonthlyReport", new[] { "MdLocationId" });
            DropIndex("dbo.CentralMonthlyReportSection", new[] { "UpdatedById" });
            DropIndex("dbo.CentralMonthlyReportSection", new[] { "InsertedById" });
            DropIndex("dbo.CentralMonthlyReportSection", new[] { "IsDeleted" });
            DropIndex("dbo.CentralMonthlyReportSection", new[] { "CentralMonthlyReportId" });
            DropIndex("dbo.CentralMonthlyReportSubSection", new[] { "UpdatedById" });
            DropIndex("dbo.CentralMonthlyReportSubSection", new[] { "InsertedById" });
            DropIndex("dbo.CentralMonthlyReportSubSection", new[] { "IsDeleted" });
            DropIndex("dbo.CentralMonthlyReportSubSection", new[] { "CentralMonthlyReportSectionId" });
            DropIndex("dbo.CentralMonthlyReportData", new[] { "UpdatedById" });
            DropIndex("dbo.CentralMonthlyReportData", new[] { "InsertedById" });
            DropIndex("dbo.CentralMonthlyReportData", new[] { "IsDeleted" });
            DropIndex("dbo.CentralMonthlyReportData", new[] { "FieldName" });
            DropIndex("dbo.CentralMonthlyReportData", new[] { "CentralMonthlyReportSubSectionId" });
            DropIndex("dbo.AuditClient", new[] { "UpdatedById" });
            DropIndex("dbo.AuditClient", new[] { "InsertedById" });
            DropIndex("dbo.AuditClient", new[] { "IsDeleted" });
            DropIndex("dbo.RoleGroupPropertyUserMapping", new[] { "UpdatedById" });
            DropIndex("dbo.RoleGroupPropertyUserMapping", new[] { "InsertedById" });
            DropIndex("dbo.RoleGroupPropertyUserMapping", new[] { "IsDeleted" });
            DropIndex("dbo.RoleGroupPropertyUserMapping", new[] { "RoleGroupPropertyId" });
            DropIndex("dbo.RoleGroupPropertyUserMapping", new[] { "UserId" });
            DropIndex("dbo.AspNetUserRoles", new[] { "RoleId" });
            DropIndex("dbo.AspNetUserRoles", new[] { "UserId" });
            DropIndex("dbo.AspNetRoles", "RoleNameIndex");
            DropIndex("dbo.AspNetRoles", new[] { "UpdatedById" });
            DropIndex("dbo.AspNetRoles", new[] { "InsertedById" });
            DropIndex("dbo.MDRoleGroupProperty", new[] { "UpdatedById" });
            DropIndex("dbo.MDRoleGroupProperty", new[] { "InsertedById" });
            DropIndex("dbo.MDRoleGroupProperty", new[] { "IsDeleted" });
            DropIndex("dbo.MDRoleGroupProperty", new[] { "MDLocationId" });
            DropIndex("dbo.MDRoleGroupProperty", new[] { "MDEnterpriseId" });
            DropIndex("dbo.MDRoleGroupProperty", new[] { "RoleId" });
            DropIndex("dbo.MDLocation", new[] { "UpdatedById" });
            DropIndex("dbo.MDLocation", new[] { "InsertedById" });
            DropIndex("dbo.MDLocation", new[] { "IsDeleted" });
            DropIndex("dbo.MDLocation", new[] { "MDEnterpriseId" });
            DropIndex("dbo.MDLocation", new[] { "LocationTypeId" });
            DropIndex("dbo.MDLocation", new[] { "LocationParentId" });
            DropIndex("dbo.Enumeration", new[] { "UpdatedById" });
            DropIndex("dbo.Enumeration", new[] { "InsertedById" });
            DropIndex("dbo.Enumeration", new[] { "IsDeleted" });
            DropIndex("dbo.EnumerationItem", new[] { "UpdatedById" });
            DropIndex("dbo.EnumerationItem", new[] { "InsertedById" });
            DropIndex("dbo.EnumerationItem", new[] { "IsDeleted" });
            DropIndex("dbo.EnumerationItem", new[] { "EnumerationId" });
            DropIndex("dbo.Country", new[] { "UpdatedById" });
            DropIndex("dbo.Country", new[] { "InsertedById" });
            DropIndex("dbo.Country", new[] { "IsDeleted" });
            DropIndex("dbo.MDEnterprise", new[] { "UpdatedById" });
            DropIndex("dbo.MDEnterprise", new[] { "InsertedById" });
            DropIndex("dbo.MDEnterprise", new[] { "IsDeleted" });
            DropIndex("dbo.MDEnterprise", new[] { "CountryId" });
            DropIndex("dbo.MDEnterprise", new[] { "EnterpriseTypeId" });
            DropIndex("dbo.MDEnterprise", new[] { "EnterpriseParentId" });
            DropIndex("dbo.MDEnterpriseUserMapping", new[] { "UpdatedById" });
            DropIndex("dbo.MDEnterpriseUserMapping", new[] { "InsertedById" });
            DropIndex("dbo.MDEnterpriseUserMapping", new[] { "IsDeleted" });
            DropIndex("dbo.MDEnterpriseUserMapping", new[] { "MDEnterpriseId" });
            DropIndex("dbo.MDEnterpriseUserMapping", new[] { "UserId" });
            DropIndex("dbo.AspNetUserLogins", new[] { "UserId" });
            DropIndex("dbo.CredentialSource", new[] { "UpdatedById" });
            DropIndex("dbo.CredentialSource", new[] { "InsertedById" });
            DropIndex("dbo.CredentialSource", new[] { "IsDeleted" });
            DropIndex("dbo.AspNetUserClaims", new[] { "UserId" });
            DropIndex("dbo.AspNetUsers", "UserNameIndex");
            DropIndex("dbo.AspNetUsers", new[] { "CredentialSourceId" });
            DropIndex("dbo.Attachments", new[] { "UpdatedById" });
            DropIndex("dbo.Attachments", new[] { "InsertedById" });
            DropIndex("dbo.Attachments", new[] { "IsDeleted" });
            DropTable("dbo.WorkflowTaskView",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowTaskView_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.WorkflowTaskViewAuthorize",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowTaskViewAuthorize_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.WorkflowHistory",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowHistory_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.WorkflowParameter",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowParameter_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.WorkflowStateControlAuthorize",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowStateControlAuthorize_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.WorkflowStateTaskAuthorize",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowStateTaskAuthorize_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.WorkflowStateTask",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowStateTask_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.WorkflowStateEmailAuthorize",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowStateEmailAuthorize_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.WorkflowStateEmail",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowStateEmail_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.WorkflowStateCommandAuthorize",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowStateCommandAuthorize_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.WorkflowStateCommand",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowStateCommand_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.WorkflowInstance",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowInstance_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.WorkflowState",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowState_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.WorkflowStateControl",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowStateControl_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.WorkflowControl",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowControl_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.WorkflowConfiguration",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowConfiguration_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.WorkflowActor",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_WorkflowActor_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.SampleCrud",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_SampleCrud_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.RegulatoryNonCompliance",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RegulatoryNonCompliance_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.RefreshToken",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RefreshToken_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.RCDMonthlyReportLocation",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RCDMonthlyReportLocation_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.RCDMonthlyReport",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RCDMonthlyReport_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.RCDMonthlyReportSection",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RCDMonthlyReportSection_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.RCDMonthlyReportSubSection",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RCDMonthlyReportSubSection_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.RCDMonthlyReportData",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RCDMonthlyReportData_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.HistoryTrackingValue",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_HistoryTrackingValue_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.HistoryTracking",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_HistoryTracking_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.FacilityMonthlyReportTemplate",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportTemplate_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.FacilityMonthlyReportSectionTemplate",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportSectionTemplate_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.FacilityMonthlyReportSubSectionTemplate",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportSubSectionTemplate_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.FacilityMonthlyReportDataTemplate",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportDataTemplate_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.FacilityMonthlyReport",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReport_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.FacilityMonthlyReportSection",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportSection_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.FacilityMonthlyReportSubSection",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportSubSection_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.FacilityMonthlyReportData",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportData_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.EmailTemplate",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_EmailTemplate_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.EmailSent",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_EmailSent_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.EmailQueue",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_EmailQueue_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.CentralReportMember",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_CentralReportMember_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.CentralMonthlyReportMember",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_CentralMonthlyReportMember_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.CentralMonthlyReport",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_CentralMonthlyReport_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.CentralMonthlyReportSection",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_CentralMonthlyReportSection_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.CentralMonthlyReportSubSection",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_CentralMonthlyReportSubSection_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.CentralMonthlyReportData",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_CentralMonthlyReportData_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.AuditClient",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_AuditUser_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.RoleGroupPropertyUserMapping",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RoleGroupPropertyUserMapping_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.AspNetUserRoles");
            DropTable("dbo.AspNetRoles",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_ApplicationRole_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.MDRoleGroupProperty",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDRoleGroupProperty_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.MDLocation",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDLocation_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.Enumeration",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_Enumeration_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.EnumerationItem",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_EnumerationItem_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.Country",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_Country_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.MDEnterprise",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDEnterprise_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.MDEnterpriseUserMapping",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDEnterpriseUserMapping_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.AspNetUserLogins");
            DropTable("dbo.CredentialSource",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_CredentialSource_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.AspNetUserClaims");
            DropTable("dbo.AspNetUsers",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_ApplicationUser_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.Attachments",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_Attachment_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
