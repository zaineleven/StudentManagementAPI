using Microsoft.Data.Sqlite;

namespace StudentManagementAPI.Data
{
    public class DbInitializer
    {
        private readonly string _connectionString;

        public DbInitializer(IConfiguration configuration, IWebHostEnvironment env)
        {
            var rawConnectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
                
            var builder = new SqliteConnectionStringBuilder(rawConnectionString);
            var dbPath = builder.DataSource;
            
            if (!Path.IsPathRooted(dbPath))
            {
                dbPath = Path.Combine(env.ContentRootPath, dbPath);
                builder.DataSource = dbPath;
            }
            
            _connectionString = builder.ToString();

            var directory = Path.GetDirectoryName(dbPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            CreateTables();
        }

        private void CreateTables()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            string query = @"
            CREATE TABLE IF NOT EXISTS Students (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                RollNo TEXT NOT NULL,
                Email TEXT,
                Phone TEXT,
                Department TEXT,
                Semester INTEGER
            );";

            using var command = new SqliteCommand(query, connection);
            command.ExecuteNonQuery();
        }
    }
}