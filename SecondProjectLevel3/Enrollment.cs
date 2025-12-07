using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondProjectLevel3
{
    public class Enrollment
    {
        public int EnrollID { get; set; }
        public int StudentID { get; set; }
        public int CourseID { get; set; }

        public DateTime EnrollmentDate { get; set; }
        public int Progress { get; set; }
    }

}
