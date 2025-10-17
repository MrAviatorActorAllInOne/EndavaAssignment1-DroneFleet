using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Exceptions
{
    internal class NoCargoLoadedException : Exception
    {
        public NoCargoLoadedException()
            : base("Cannot unload cargo. The drone has no cargo loaded.") { }

        public NoCargoLoadedException(string droneName)
            : base($"Drone '{droneName}' has no cargo to unload.") { }
    }
}
