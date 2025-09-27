using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace p3_001
{
    public class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string SSN { get; set; }
        public string CourseName { get; set; }
        public int Duration { get; set; }

        public void Learn()
        {
            Console.WriteLine("Students can learn in Academy");

        }
        public void DoProject()
        {
            Console.WriteLine("Students do project in bootcamps");
        }
    }
}
