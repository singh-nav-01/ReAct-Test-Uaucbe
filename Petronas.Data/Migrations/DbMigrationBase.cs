using System;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.IO;
using System.Linq;
using System.Web;

namespace Petronas.Data.Migrations
{
    public abstract class DbMigrationBase : DbMigration
    {
        #region <Fields & Constants>

        protected readonly DbContext Context;

        #endregion

        #region Constructors
        public DbMigrationBase()
        {
        }

        public DbMigrationBase(DbContext context)
        {
            this.Context = context;
        }
        #endregion

        #region Properties
        public string MigrationsRootFolderPath
        {
            get
            {
                if (HttpContext.Current == null)
                    return AppDomain.CurrentDomain.BaseDirectory;

                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bin");
            }
        }
        #endregion

        #region Public Methods
        internal void ExecuteSqlFilesWithinFolder(string migrationsFolderName)
        {
            if (migrationsFolderName.StartsWith(@"\"))
                migrationsFolderName = migrationsFolderName.Substring(1);

            var fullFolderPath = Path.Combine(MigrationsRootFolderPath, migrationsFolderName);
            RecursivelyExecuteSqlFilesInFolder(fullFolderPath);
        }

        internal void ExecuteSqlFiles(string sqlFilePath)
        {
            if (sqlFilePath.StartsWith(@"\"))
                sqlFilePath = sqlFilePath.Substring(1);

            var fullFilePath = Path.Combine(MigrationsRootFolderPath, sqlFilePath);
            ExecuteSqlScriptInFile(fullFilePath);
        }

        internal void AddForeignKeyNoCheckConstraint(string dependentTable, string dependentColumn, string principalTable, string principalColumn)
        {
            var addForeignKeyNoCheckConstraintCommand = GenerateAddForeignKeyNoCheckConstraint(dependentTable, dependentColumn, principalTable, principalColumn);
            var alterCheckConstraintCommand = GenerateAlterCheckConstraint(dependentTable, dependentColumn, principalTable, principalColumn);
            this.Sql(addForeignKeyNoCheckConstraintCommand);
            this.Sql(alterCheckConstraintCommand);
        }
        #endregion

        #region Private Methods

        private void RecursivelyExecuteSqlFilesInFolder(string fullFolderPath)
        {
            if (!Directory.Exists(fullFolderPath))
            {
                return;
            }

            var files = Directory.EnumerateFiles(fullFolderPath, "*.*", SearchOption.TopDirectoryOnly)
                 .Where(f => f.ToLowerInvariant().EndsWith(".sql")).OrderBy(f => f);

            foreach (var file in files)
            {
                ExecuteSqlScriptInFile(file);
            }

            Directory.EnumerateDirectories(fullFolderPath).OrderBy(d => d).ToList().ForEach(directory =>
            {
                RecursivelyExecuteSqlFilesInFolder(directory);
            }
            );
        }

        private void ExecuteSqlScriptInFile(string filePath)
        {
            var query = File.ReadAllText(filePath);
            if (string.IsNullOrEmpty(query))
                return;
            ExecuteSqlScript(query);
        }

        private void ExecuteSqlScript(string sqlScript)
        {
            //Split the scripts by GO statement and execute the scripts. This will be helpful scenarios like scripts with huge seed data. To avoid connection issues, instead split the single file into multiple files
            //Just add a go statement in every 300 inserts
            sqlScript = sqlScript.Replace("\r\n\tgo", "\r\nGO");
            sqlScript = sqlScript.Replace("\r\n\tGo", "\r\nGO");
            sqlScript = sqlScript.Replace("\r\n\tgO", "\r\nGO");
            sqlScript = sqlScript.Replace("\r\n\tGO", "\r\nGO");

            sqlScript = sqlScript.Replace("go\t\r\n", "GO\r\n");
            sqlScript = sqlScript.Replace("Go\t\r\n", "GO\r\n");
            sqlScript = sqlScript.Replace("gO\t\r\n", "GO\r\n");
            sqlScript = sqlScript.Replace("GO\t\r\n", "GO\r\n");

            sqlScript = sqlScript.Replace("\r\ngo\r\n", "\r\nGO\r\n");
            sqlScript = sqlScript.Replace("\r\nGo\r\n", "\r\nGO\r\n");
            sqlScript = sqlScript.Replace("\r\ngO\r\n", "\r\nGO\r\n");

            string[] sql = sqlScript.Split(new[] { "\r\nGO\r\n" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var sqlCommand in sql)
            {
                var sqlToRun = sqlCommand;
                if (!string.IsNullOrWhiteSpace(sqlToRun))
                {
                    if (sqlToRun.ToLowerInvariant().EndsWith("go"))
                        sqlToRun = sqlToRun.Substring(0, sqlCommand.Length - 2);

                    if (sqlToRun.ToLowerInvariant().StartsWith("go"))
                        sqlToRun = sqlToRun.Substring(2);

                    if (Context != null)
                    {
                        Context.Database.ExecuteSqlCommand(sqlToRun);
                    }
                    else
                    {
                        Sql(sqlToRun);
                    }
                }
            }
        }

        private string GenerateAddForeignKeyNoCheckConstraint(string dependentTable, string dependentColumn, string principalTable, string principalColumn)
        {
            string fkName = $"[FK_{dependentTable}_{principalTable}_{dependentColumn}]";
            string commandAddFK = $"ALTER TABLE {dependentTable} WITH NOCHECK" + Environment.NewLine
                + $"ADD CONSTRAINT {fkName} FOREIGN KEY([{dependentColumn}])" + Environment.NewLine
                + $"REFERENCES {principalTable}({principalColumn})";

            return commandAddFK;
        }

        private string GenerateAlterCheckConstraint(string dependentTable, string dependentColumn, string principalTable, string principalColumn)
        {
            string fkName = $"[FK_{dependentTable}_{principalTable}_{dependentColumn}]";
            string commandAddFK = $"ALTER TABLE {dependentTable} CHECK CONSTRAINT {fkName}";

            return commandAddFK;
        }

        #endregion
    }
}
