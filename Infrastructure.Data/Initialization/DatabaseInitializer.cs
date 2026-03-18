using MySql.Data.MySqlClient;
using System;

namespace Infrastructure.Data.Initialization
{
    public class DatabaseInitializer
    {
        private readonly string _connectionStringWithoutDatabase;
        private readonly string _connectionStringWithDatabase;
        private const string DatabaseName = "StudentGradeDB";

        public DatabaseInitializer(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new ArgumentException("Connection string cannot be null or empty", nameof(connectionString));
            }

            try
            {
                var connBuilder = new MySqlConnectionStringBuilder(connectionString);

                // Create connection string without database name
                _connectionStringWithoutDatabase = new MySqlConnectionStringBuilder
                {
                    Server = connBuilder.Server,
                    UserID = connBuilder.UserID,
                    Password = connBuilder.Password,
                    IntegratedSecurity = connBuilder.IntegratedSecurity,
                    Port = connBuilder.Port,
                    SslMode = connBuilder.SslMode,
                    ConnectionTimeout = 10
                }.ConnectionString;

                // Keep original connection string with database
                _connectionStringWithDatabase = connectionString;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Invalid connection string format: {ex.Message}", ex);
            }
        }

        public bool Initialize()
        {
            try
            {
                // Test basic connection first
                if (!TestConnection())
                {
                    Console.WriteLine("❌ Cannot connect to MySQL server.");
                    Console.WriteLine("Make sure:");
                    Console.WriteLine("  1. MySQL Server is running");
                    Console.WriteLine("  2. Server is on localhost:3306");
                    Console.WriteLine("  3. Check your connection string in App.config");
                    return false;
                }

                Console.WriteLine("✅ Connected to MySQL server");

                // Check if database exists
                if (!DatabaseExists())
                {
                    Console.WriteLine("📦 Database not found. Creating database and tables...");
                    CreateDatabase();
                    CreateTables();
                    Console.WriteLine("✅ Database initialized successfully!");
                    return true;
                }

                Console.WriteLine("✅ Database already exists");

                // Verify tables exist
                if (!TablesExist())
                {
                    Console.WriteLine("📦 Tables not found. Creating tables...");
                    CreateTables();
                    Console.WriteLine("✅ Tables created successfully!");
                    return true;
                }

                Console.WriteLine("✅ Database is fully initialized.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Database initialization failed: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return false;
            }
        }

        private bool TestConnection()
        {
            try
            {
                Console.WriteLine("🔍 Testing connection to MySQL server...");
                using (var connection = new MySqlConnection(_connectionStringWithoutDatabase))
                {
                    connection.Open();
                    Console.WriteLine("✅ Connection successful");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Connection test failed: {ex.Message}");
                return false;
            }
        }

        private bool DatabaseExists()
        {
            try
            {
                Console.WriteLine($"🔍 Checking if database '{DatabaseName}' exists...");
                using (var connection = new MySqlConnection(_connectionStringWithoutDatabase))
                {
                    connection.Open();
                    using (var command = new MySqlCommand(
                        $"SELECT SCHEMA_NAME FROM INFORMATION_SCHEMA.SCHEMATA WHERE SCHEMA_NAME = '{DatabaseName}'",
                        connection))
                    {
                        var result = command.ExecuteScalar();
                        bool exists = result != null;
                        Console.WriteLine(exists ? $"✅ Database '{DatabaseName}' exists" : $"❌ Database '{DatabaseName}' not found");
                        return exists;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error checking database: {ex.Message}");
                return false;
            }
        }

        private bool TablesExist()
        {
            try
            {
                Console.WriteLine("🔍 Checking if tables exist...");
                using (var connection = new MySqlConnection(_connectionStringWithDatabase))
                {
                    connection.Open();
                    using (var command = new MySqlCommand(
                        "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME IN ('Students', 'StudentCourses')",
                        connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            int tableCount = 0;
                            while (reader.Read())
                            {
                                tableCount++;
                            }
                            bool allTablesExist = tableCount == 2;
                            Console.WriteLine(allTablesExist ? "✅ Both tables exist" : $"⚠️ Only {tableCount}/2 tables found");
                            return allTablesExist;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error checking tables: {ex.Message}");
                return false;
            }
        }

        private void CreateDatabase()
        {
            Console.WriteLine($"📝 Creating database '{DatabaseName}'...");
            using (var connection = new MySqlConnection(_connectionStringWithoutDatabase))
            {
                connection.Open();
                using (var command = new MySqlCommand(
                    $"CREATE DATABASE IF NOT EXISTS {DatabaseName} CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci",
                    connection))
                {
                    command.ExecuteNonQuery();
                    Console.WriteLine("✅ Database created");
                }
            }
        }

        private void CreateTables()
        {
            Console.WriteLine("📝 Creating tables...");
            const string createStudentsTable = @"
                CREATE TABLE IF NOT EXISTS Students (
                    StudentId INT AUTO_INCREMENT PRIMARY KEY,
                    StudentName VARCHAR(255) NOT NULL,
                    StudentIDNumber VARCHAR(50) NOT NULL UNIQUE,
                    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
                    UpdatedDate DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
                    INDEX idx_student_id_number (StudentIDNumber),
                    INDEX idx_student_name (StudentName)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";

            const string createCoursesTable = @"
                CREATE TABLE IF NOT EXISTS StudentCourses (
                    CourseId INT AUTO_INCREMENT PRIMARY KEY,
                    StudentId INT NOT NULL,
                    CourseName VARCHAR(255) NOT NULL,
                    Credits INT NOT NULL CHECK (Credits >= 1 AND Credits <= 4),
                    Marks INT NOT NULL CHECK (Marks >= 0 AND Marks <= 100),
                    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
                    UpdatedDate DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
                    FOREIGN KEY (StudentId) REFERENCES Students(StudentId) ON DELETE CASCADE,
                    INDEX idx_student_id (StudentId),
                    INDEX idx_course_name (CourseName)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";

            using (var connection = new MySqlConnection(_connectionStringWithDatabase))
            {
                connection.Open();

                using (var command = new MySqlCommand(createStudentsTable, connection))
                {
                    command.ExecuteNonQuery();
                    Console.WriteLine("✅ Students table created");
                }

                using (var command = new MySqlCommand(createCoursesTable, connection))
                {
                    command.ExecuteNonQuery();
                    Console.WriteLine("✅ StudentCourses table created");
                }
            }
        }
    }
}
