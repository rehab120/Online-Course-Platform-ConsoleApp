using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;


namespace SecondProjectLevel3
{
    public class EnrollmentService
    {
        public List<Enrollment> Enrollments = new List<Enrollment>();

        public EnrollmentService()
        {
            LoadEnrollments();
        }

        private void LoadEnrollments()
        {
            using (var con = Database.GetConnection())
            {
                con.Open();
                string query = @"SELECT * FROM Enrollments";
                var cmd = new MySqlCommand(query, con);
                var reader = cmd.ExecuteReader();

                Enrollments.Clear();

                while (reader.Read())
                {
                    Enrollments.Add(new Enrollment
                    {
                        EnrollID = Convert.ToInt32(reader["EnrollID"]),
                        StudentID = Convert.ToInt32(reader["StudentID"]),
                        CourseID = Convert.ToInt32(reader["CourseID"]),
                        EnrollmentDate = Convert.ToDateTime(reader["EnrollmentDate"]),
                        Progress = Convert.ToInt32(reader["Progress"])
                    });
                }
            }
        }

        public void EnrollStudent(int studentID, int courseID)
        {
            // 1️⃣ Check if student already enrolled (without lambda)
            foreach (var item in Enrollments)
            {
                if (item.StudentID == studentID && item.CourseID == courseID)
                {
                    Console.WriteLine("\n❌ You are already enrolled in this course!");
                    return;
                }
            }

            // 2️⃣ Create new enrollment
            Enrollment e = new Enrollment
            {
                StudentID = studentID,
                CourseID = courseID,
                EnrollmentDate = DateTime.Now,
                Progress = 0
            };

            // 3️⃣ Save in Database
            using (var con = Database.GetConnection())
            {
                con.Open();

                string query = @"INSERT INTO Enrollments 
                         (StudentID, CourseID, EnrollmentDate, Progress)
                         VALUES (@s, @c, @d, @p)";

                var cmd = new MySqlCommand(query, con);

                cmd.Parameters.AddWithValue("@s", e.StudentID);
                cmd.Parameters.AddWithValue("@c", e.CourseID);
                cmd.Parameters.AddWithValue("@d", e.EnrollmentDate);
                cmd.Parameters.AddWithValue("@p", e.Progress);

                cmd.ExecuteNonQuery();

                e.EnrollID = (int)cmd.LastInsertedId;
            }

            // 4️⃣ Add to local list
            Enrollments.Add(e);

            Console.WriteLine("\n✔ Student Enrolled Successfully.");
        }


        /*        public void ViewEnrollments()
                {
                    Console.WriteLine("\n--- All Enrollments (From List) ---");
                    foreach (var e in Enrollments)
                    {
                        Console.WriteLine(
                            $"EnrollID: {e.EnrollID} | StudentID: {e.StudentID} | CourseID: {e.CourseID} | Progress: {e.Progress}%");
                    }
                }*/
        public void ViewEnrollments(StudentService studentService, CourseService courseService)
        {
            Console.WriteLine("\n       All Enrollments (With Names)      ");
            Console.WriteLine("-----------------------------------------------");

            foreach (var e in Enrollments)
            {
                // Find student without lambda
                Student student = null;
                foreach (var s in studentService.Students)
                {
                    if (s.StudentID == e.StudentID)
                    {
                        student = s;
                        break;
                    }
                }

                // Find course without lambda
                Course course = null;
                foreach (var c in courseService.Courses)
                {
                    if (c.CourseID == e.CourseID)
                    {
                        course = c;
                        break;
                    }
                }

                string studentName = student != null ? student.Name : "Unknown";
                string courseTitle = course != null ? course.Title : "Unknown";

                Console.WriteLine(
                    $"EnrollID: {e.EnrollID} | Student: {studentName} | Course: {courseTitle} | Progress: {e.Progress}%"
                );
            }
        }

        public void ViewStudentEnrollments(int studentId, CourseService courseService)
        {
            using (var con = Database.GetConnection())
            {
                con.Open();
                string query = "SELECT * FROM Enrollments WHERE StudentID=@id";
                var cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", studentId);

                var reader = cmd.ExecuteReader();

                Console.WriteLine("\n       My Enrollments");
                Console.WriteLine("-----------------------------");

                while (reader.Read())
                {
                    int enrollId = Convert.ToInt32(reader["EnrollID"]);
                    int courseId = Convert.ToInt32(reader["CourseID"]);
                    int progress = Convert.ToInt32(reader["Progress"]);

                    // Find course manually (no lambda)
                    Course course = null;
                    foreach (var c in courseService.Courses)
                    {
                        if (c.CourseID == courseId)
                        {
                            course = c;
                            break;
                        }
                    }

                    string courseName = course != null ? course.Title : "Unknown";

                    Console.WriteLine($"EnrollID: {enrollId} | Course Name: {courseName} | Progress: {progress}%");
                }
            }
        }

        public void CancelEnrollment(int enrollId)
        {
            // 1️⃣ Check if the enrollment exists in the List
            Enrollment target = null;
            foreach (var e in Enrollments)
            {
                if (e.EnrollID == enrollId)
                {
                    target = e;
                    break;
                }
            }

            if (target == null)
            {
                Console.WriteLine("\n Enrollment not found!");
                return;
            }

            // 2️⃣ Delete from database
            using (var con = Database.GetConnection())
            {
                con.Open();
                string query = "DELETE FROM Enrollments WHERE EnrollID=@id";
                var cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", enrollId);
                cmd.ExecuteNonQuery();
            }

            // 3️⃣ Remove from List<T>
            Enrollments.Remove(target);

            Console.WriteLine("\n Course cancelled successfully!");
        }










    }


}
