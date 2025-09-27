using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace p3_001
{
    public class Makeen
    {
        public string AcademyName { get; set; }
        public string Website { get; set; }
        public string Address { get; set; }
        public int Number { get; set; }
        public string Leader { get; set; }
        public  DateTime YearOfEstablishment { get; set; }
        public string BusinessPurpose { get; set; }



        public void StudentAdmission()
        {
            Console.WriteLine("If you pass in the Entrance Exam you can join in the Bootcamp");

        }
        public void StudentExplosion()
        {
            Console.WriteLine("If you dont do your homework makeen can Explosion you");
        }


        public void OffersCourse()
        {
            Console.WriteLine("This Academy Offers Cours");
        }

    }
}
