using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Exceptions
{
    internal class DroneAirborneChargingException : Exception
    {
        public DroneAirborneChargingException()
        : base("Cannot charge the drone while it is airborne.") { }
    }
}
