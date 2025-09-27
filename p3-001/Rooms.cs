using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace p3_001
{
    public class Rooms
    {
        public string Name { get; set; }
        public int Capacity { get; set; }
        public string Purpose { get; set; }
        public string Facilities { get; set; }
        public string Space {  get; set; }
        
        public void ProvidingService()
        {
            Console.WriteLine("Rooms can provide different service");
        }
    }
}
