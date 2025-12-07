using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace SecondProjectLevel3
{
    public class StudentService
    {
        public List<Student> Students = new List<Student>();

        public StudentService()
        {
            LoadStudentsFromDatabase();
        }

        // Load students from DB → fill List<T>
        private void LoadStudentsFromDatabase()
        {
            using (var con = Database.GetConnection())
            {
                con.Open();
                string query = "SELECT * FROM Students";
                var cmd = new MySqlCommand(query, con);
                var reader = cmd.ExecuteReader();

                Students.Clear();

                while (reader.Read())
                {
                    Students.Add(new Student
                    {
                        StudentID = Convert.ToInt32(reader["StudentID"]),
                        Name = reader["Name"].ToString(),
                        Username = reader["Username"].ToString()
                    });
                }
            }
        }

        // Add a student (List + DB)
        public void AddStudent(Student s)
        {
            using (var con = Database.GetConnection())
            {
                con.Open();
                string query = "INSERT INTO Students (Name, Email) VALUES (@n, @e)";
                var cmd = new MySqlCommand(query, con);

                cmd.Parameters.AddWithValue("@n", s.Name);
                cmd.Parameters.AddWithValue("@e", s.Username);

                cmd.ExecuteNonQuery();

                // get the generated ID
                s.StudentID = (int)cmd.LastInsertedId;
            }

            // Add to List<T>
            Students.Add(s);

            Console.WriteLine("Student Added Successfully.");
        }

        // View students (from List only)
        public void ViewStudents()
        {
            Console.WriteLine("\n        All Students           ");
            Console.WriteLine("-----------------------------------");
            foreach (Student s in Students)
            {
                Console.WriteLine($"ID: {s.StudentID} | Name: {s.Name} | Username: {s.Username}");
            }
        }

        // Optional: Search Student by ID
        public Student FindStudent(int id)
        {
            return Students.Find(s => s.StudentID == id);
        }
    }




}
