namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddActivityNames2UAUCReport : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "ActivityNames", c => c.String());

            var path = System.IO.Path.GetDirectoryName(
                        System.Reflection.Assembly.GetExecutingAssembly().GetName().CodeBase);

            path = path.Substring(6);
            SqlFile(path + @"\Migrations\Scripts\20200907_SP_UPDATE_PARENTCHECKLIST.sql");
            SqlFile(path + @"\Migrations\Scripts\20200917_SP_UPDATE_ACTIVITY_NAMES.sql");
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "ActivityNames");
        }
    }
}
