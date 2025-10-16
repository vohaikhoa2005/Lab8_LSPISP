using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSPISP
{
    public class Ariplane: IDriveable, IFlyable
    {
        public void Drive()
        {
            Console.WriteLine("Airplane is driving on the runway");
        }
        public void Fly()
        {
            Console.WriteLine("Airplane is flying");
        }
    }

}
