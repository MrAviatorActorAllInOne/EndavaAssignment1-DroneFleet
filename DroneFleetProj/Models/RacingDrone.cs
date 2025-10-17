using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Models
{
    internal class RacingDrone: DroneBase, IDrone
    {
        public RacingDrone(string id, string model) : base(id, model)
        {
            NavigationDurationSeconds = 2.0;
        }
    }
}
