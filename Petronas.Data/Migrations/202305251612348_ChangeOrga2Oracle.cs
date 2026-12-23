namespace Petronas.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class ChangeOrga2Oracle : DbMigrationBase
    {
        public override void Up()
        {
            MoveTable(name: "orga.Company", newSchema: "oracle");
            MoveTable(name: "orga.EmployeeBasic", newSchema: "oracle");
            MoveTable(name: "orga.OrganizationUnit", newSchema: "oracle");
            AddColumn("dbo.AspNetUsers", "OracleCompanyName", c => c.String(maxLength: 255));
            AddColumn("dbo.UAUCReport", "OracleCompanyName", c => c.String(maxLength: 255));
            DropColumn("dbo.AspNetUsers", "OrgaCompanyName");
            DropColumn("dbo.UAUCReport", "OrgaCompanyName");

            var path = System.IO.Path.GetDirectoryName(
                        System.Reflection.Assembly.GetExecutingAssembly().GetName().CodeBase);
            path = path.Substring(6);

            SqlFile(path + @"\Migrations\ScriptOracle\oracle.SP_SyncCompany.sql");
            SqlFile(path + @"\Migrations\ScriptOracle\oracle.SP_SyncEmployeeBasic.sql");
            SqlFile(path + @"\Migrations\ScriptOracle\oracle.SP_SyncOrganizationUnit.sql");
        }

        public override void Down()
        {
            AddColumn("dbo.UAUCReport", "OrgaCompanyName", c => c.String(maxLength: 255));
            AddColumn("dbo.AspNetUsers", "OrgaCompanyName", c => c.String(maxLength: 255));
            DropColumn("dbo.UAUCReport", "OracleCompanyName");
            DropColumn("dbo.AspNetUsers", "OracleCompanyName");
            MoveTable(name: "oracle.OrganizationUnit", newSchema: "orga");
            MoveTable(name: "oracle.EmployeeBasic", newSchema: "orga");
            MoveTable(name: "oracle.Company", newSchema: "orga");
        }
    }
}
