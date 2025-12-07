using MySql.Data.MySqlClient;
using SecondProjectLevel3;
using System;

public class AuthService
{
    public Student LoggedStudent = null;
    public Admin LoggedAdmin = null;

    // REGISTER student
    public void Register()
    {
        Student s = new Student();

        Console.Write("Enter Name: ");
        s.Name = Console.ReadLine();

        Console.Write("Enter Username: ");
        s.Username = Console.ReadLine();

        Console.Write("Enter Password: ");
        s.Password = Console.ReadLine();

        using (var con = Database.GetConnection())
        {
            con.Open();
            string query =
                "INSERT INTO Students (Name, Username, Password) VALUES (@n, @u, @p)";
            var cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@n", s.Name);
            cmd.Parameters.AddWithValue("@u", s.Username);
            cmd.Parameters.AddWithValue("@p", s.Password);

            cmd.ExecuteNonQuery();
        }

        Console.WriteLine("\nRegistration Successful! ");
        Console.WriteLine("Please login to continue...\n");

        // Go to login directly
        LoginLoop();
    }

    // LOGIN loop for both Student/Admin
    public void LoginLoop()
    {
        while (true)
        {
            Console.Write("Username (0 to cancel): ");
            string user = Console.ReadLine();
            if (user == "0") break;

            Console.Write("Password: ");
            string pw = Console.ReadLine();

            using (var con = Database.GetConnection())
            {
                con.Open();

                // Check Admin first
                string queryAdmin = "SELECT * FROM Admins WHERE Username=@u AND Password=@p";
                var cmdAdmin = new MySqlCommand(queryAdmin, con);
                cmdAdmin.Parameters.AddWithValue("@u", user);
                cmdAdmin.Parameters.AddWithValue("@p", pw);
                var readerAdmin = cmdAdmin.ExecuteReader();

                if (readerAdmin.Read())
                {
                    LoggedAdmin = new Admin
                    {
                        AdminID = Convert.ToInt32(readerAdmin["AdminID"]),
                        Username = user
                    };
                    Console.WriteLine("\nAdmin Login Success! Welcome Admin.");
                    return;
                }

                readerAdmin.Close();

                // Check Student
                string queryStudent = "SELECT * FROM Students WHERE Username=@u AND Password=@p";
                var cmdStudent = new MySqlCommand(queryStudent, con);
                cmdStudent.Parameters.AddWithValue("@u", user);
                cmdStudent.Parameters.AddWithValue("@p", pw);
                var readerStudent = cmdStudent.ExecuteReader();

                if (readerStudent.Read())
                {
                    LoggedStudent = new Student
                    {
                        StudentID = Convert.ToInt32(readerStudent["StudentID"]),
                        Name = readerStudent["Name"].ToString(),
                        Username = user
                    };
                    Console.WriteLine($"\nStudent Login Success! Welcome {LoggedStudent.Name}");
                    return;
                }
            }

            Console.WriteLine("Invalid Credentials! Try again or enter 0 to cancel.");
        }
    }

    // LOGOUT
    public void Logout()
    {
        LoggedAdmin = null;
        LoggedStudent = null;
        Console.WriteLine("Logged out successfully.");
    }
}
