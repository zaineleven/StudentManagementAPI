using Microsoft.Data.Sqlite;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Data
{
    public class StudentRepository
    {
        private readonly string _connectionString;

        public StudentRepository(IConfiguration configuration, IWebHostEnvironment env)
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
        }

        // Get all students
        public List<Student> GetAllStudents()
        {
            List<Student> students = new List<Student>();

            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

                string query = "SELECT * FROM Students";

                using (var command = new SqliteCommand(query, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            students.Add(new Student
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                RollNo = reader.GetString(2),
                                Email = reader.IsDBNull(3) ? null : reader.GetString(3),
                                Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
                                Department = reader.IsDBNull(5) ? null : reader.GetString(5),
                                Semester = reader.GetInt32(6)
                            });
                        }
                    }
                }
            }

            return students;
        }

        // Get student by roll number
        public Student? GetStudentByRollNo(string rollNo)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

                string query = "SELECT * FROM Students WHERE RollNo = @RollNo";

                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@RollNo", rollNo);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Student
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                RollNo = reader.GetString(2),
                                Email = reader.IsDBNull(3) ? null : reader.GetString(3),
                                Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
                                Department = reader.IsDBNull(5) ? null : reader.GetString(5),
                                Semester = reader.GetInt32(6)
                            };
                        }
                    }
                }
            }

            return null;
        }

        // Add a student
        public void AddStudent(Student student)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

                string query = @"
                INSERT INTO Students 
                (Name, RollNo, Email, Phone, Department, Semester)
                VALUES 
                (@Name, @RollNo, @Email, @Phone, @Department, @Semester)";

                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", student.Name);
                    command.Parameters.AddWithValue("@RollNo", student.RollNo);
                    command.Parameters.AddWithValue("@Email", (object?)student.Email ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Phone", (object?)student.Phone ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Department", (object?)student.Department ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Semester", student.Semester);
                    command.ExecuteNonQuery();
                }
            }
        }

        // Delete student by roll number
        public bool DeleteStudentByRollNo(string rollNo)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

                string query = "DELETE FROM Students WHERE RollNo = @RollNo";

                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@RollNo", rollNo);

                    int rows = command.ExecuteNonQuery();
                    return rows > 0;
                }
            }
        }

        // Update student by ID
        public bool UpdateStudent(Student student)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

                string query = @"
                UPDATE Students
                SET
                    Name = @Name,
                    RollNo = @RollNo,
                    Email = @Email,
                    Phone = @Phone,
                    Department = @Department,
                    Semester = @Semester
                WHERE Id = @Id";

                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", student.Id);
                    command.Parameters.AddWithValue("@Name", student.Name);
                    command.Parameters.AddWithValue("@RollNo", student.RollNo);
                    command.Parameters.AddWithValue("@Email", (object?)student.Email ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Phone", (object?)student.Phone ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Department", (object?)student.Department ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Semester", student.Semester);

                    int rows = command.ExecuteNonQuery();
                    return rows > 0;
                }
            }
        }

        // Update student by roll number
        public bool UpdateByRollNo(string rollNo, Student student)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

                string query = @"
                UPDATE Students
                SET
                    Name = @Name,
                    Email = @Email,
                    Phone = @Phone,
                    Department = @Department,
                    Semester = @Semester
                WHERE RollNo = @RollNo";

                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@RollNo", rollNo);
                    command.Parameters.AddWithValue("@Name", student.Name);
                    command.Parameters.AddWithValue("@Email", (object?)student.Email ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Phone", (object?)student.Phone ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Department", (object?)student.Department ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Semester", student.Semester);

                    int rows = command.ExecuteNonQuery();
                    return rows > 0;
                }
            }
        }
    }
}