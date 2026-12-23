namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddEmailTemplateForNearRepeat : DbMigration
    {
        public override void Up()
        {
            var path = System.IO.Path.GetDirectoryName(
                System.Reflection.Assembly.GetExecutingAssembly().GetName().CodeBase);
            if (path != null)
            {
                path = path.Substring(6);
                SqlFile(path + @"\Migrations\Scripts\20200907_Add_Email_Template_For_Near_Repeat.sql");
            }
        }

        public override void Down()
        {
        }
    }
}
