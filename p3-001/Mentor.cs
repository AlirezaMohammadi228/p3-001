using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace p3_001
{
    public class Mentor
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public int WorkExperience { get; set; }
        public string CourseName { get; set; }

        public void Teach()
        {
            Console.WriteLine("The mentors can teach");
        }

    }
}
