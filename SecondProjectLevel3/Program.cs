using SecondProjectLevel3;
using System;


class Program
{
    static void Main()
    {
        AuthService auth = new AuthService();
        StudentService studentService = new StudentService();
        CourseService courseService = new CourseService();
        EnrollmentService enrollmentService = new EnrollmentService();

        while (true)
        {
            Console.WriteLine("\n                   Programming planet Academy              ");
            Console.WriteLine("-----------------------------------------------------------");
            Console.WriteLine("1. Register");
            Console.WriteLine("2. Login ");
            Console.WriteLine("0. Exit");
            Console.Write("Choose: ");

            string input = Console.ReadLine();
            if (input == "0") break;

            switch (input)
            {
                case "1":
                    auth.Register();
                    // After registration, login happens automatically
                    if (auth.LoggedStudent != null)
                        StudentMenu(auth, courseService, enrollmentService);
                    else if (auth.LoggedAdmin != null)
                        AdminMenu(studentService, courseService, enrollmentService, auth);
                    break;

                case "2":
                    auth.LoginLoop();
                    if (auth.LoggedStudent != null)
                        StudentMenu(auth, courseService, enrollmentService);
                    else if (auth.LoggedAdmin != null)
                        AdminMenu(studentService, courseService, enrollmentService, auth);
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
    }

    // ---------------- STUDENT MENU ----------------
    static void StudentMenu(AuthService auth, CourseService courseService, EnrollmentService enrollmentService)
    {
        while (auth.LoggedStudent != null)
        {
            Console.WriteLine("\n            Student Menu          ");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine("1. View Courses");
            Console.WriteLine("2. Enroll In Course");
            Console.WriteLine("3. View My Enrollments");
            Console.WriteLine("4. Cancel Enrollment");
            Console.WriteLine("5. Logout");
            Console.Write("Choose: ");

            int choice = int.Parse(Console.ReadLine());
            switch (choice)
            {
                case 1:
                    courseService.ViewCourses();
                    break;
                case 2:
                    courseService.ViewCourses();
                    Console.Write("Enter Course ID: ");
                    int cid = int.Parse(Console.ReadLine());
                    enrollmentService.EnrollStudent(auth.LoggedStudent.StudentID, cid);
                    break;
                case 3:
                    enrollmentService.ViewStudentEnrollments(auth.LoggedStudent.StudentID, courseService);
                    break;
                case 4:
                    enrollmentService.ViewStudentEnrollments(auth.LoggedStudent.StudentID, courseService);
                    Console.Write("Enter EnrollID to cancel: ");
                    int eid = int.Parse(Console.ReadLine());
                    enrollmentService.CancelEnrollment(eid);
                    break;
                case 5:
                    auth.Logout();
                    break;
            }
        }
    }

    // ---------------- ADMIN MENU ----------------
    static void AdminMenu(StudentService studentService, CourseService courseService, EnrollmentService enrollmentService, AuthService auth)
    {
        while (auth.LoggedAdmin != null)
        {
            Console.WriteLine("\n          Admin Menu          ");
            Console.WriteLine("---------------------------------");
            Console.WriteLine("1. View Students");
            Console.WriteLine("2. View Courses");
            Console.WriteLine("3. Add Course");
            Console.WriteLine("4. View Enrollments");
            Console.WriteLine("5. Logout");
            Console.Write("Choose: ");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    studentService.ViewStudents();
                    break;
                case 2:
                    courseService.ViewCourses();
                    break;
                case 3:
                    AddCourseByAdmin(courseService);
                    break;
                case 4:
                    enrollmentService.ViewEnrollments(studentService, courseService);
                    break;
                case 5:
                    auth.Logout();
                    break;
            }
        }
    }

    static void AddCourseByAdmin(CourseService courseService)
    {
        Course c = new Course();

        Console.Write("Course Title: ");
        c.Title = Console.ReadLine();

        Console.Write("Description: ");
        c.Description = Console.ReadLine();

        Console.Write("Level (Beginner/Intermediate/Advanced): ");
        c.Level = Console.ReadLine();

        courseService.AddCourse(c);
    }
}



