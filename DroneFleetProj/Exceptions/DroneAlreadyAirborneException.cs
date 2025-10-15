using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Exceptions
{
    internal class DroneAlreadyAirborneException : Exception
    {
        public DroneAlreadyAirborneException() : base("Pre-flight check cannot be carried out while the drone is airborne.") { }
    }
}
