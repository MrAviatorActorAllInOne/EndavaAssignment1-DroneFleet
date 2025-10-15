using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Exceptions
{
    internal class DroneNotAirborneException : Exception
    {
        public DroneNotAirborneException()
        : base("Cannot land a drone that is not airborne.") { }

        public DroneNotAirborneException(string droneName)
            : base($"Drone '{droneName}' cannot land because it is not currently airborne.") { }
    }
}
