using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Exceptions
{
    internal class LowBatteryException : Exception
    {
        public LowBatteryException()
               : base("Battery level too low. Please charge before commencing flight.") { }
    }
}
