using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Exceptions
{
    internal class PreFlightCheckNotCompletedException : Exception
    {
        public PreFlightCheckNotCompletedException()
        : base("Cannot take off before completing the pre-flight check.") { }

        public PreFlightCheckNotCompletedException(string droneName)
            : base($"Drone '{droneName}' cannot take off before completing the pre-flight check.") { }
    }
}
