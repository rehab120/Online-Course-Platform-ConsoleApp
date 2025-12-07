using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondProjectLevel3
{
    public class Student
    {
        // Unique ID in database
        public int StudentID { get; set; }

        // Full name of the student
        public string Name { get; set; }

        // Username for login
        public string Username { get; set; }

        // Password for login
        public string Password { get; set; }

        // Optional: override ToString for easy display
        public override string ToString()
        {
            return $"ID: {StudentID} | Name: {Name} | Username: {Username}";
        }
    }



}
