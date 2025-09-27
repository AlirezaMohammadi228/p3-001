using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace p3_001
{
    public class Employee
    {
        public string Position { get; set; }
        public int WorkingHours { get; set; }
        public string name { get; set; }
        public string WorkExperience { get; set; }
        public decimal Salray { get; set; }

        public void DoWork()
        {
            Console.WriteLine("Employees can do work in they job");
        }
        public void EnterAcademy()
        {
            Console.WriteLine("Employees can enter in academy");
        }
        public void ExitAcademy()
        {
            Console.WriteLine("Employess can Exit at academy");
        }

    }
}
