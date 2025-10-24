using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Models
{
    public interface IDrone
    {
        string Id { get; }
        string Model { get; }
        double BatteryPercentage { get; }
        bool IsAirborne { get; }
        Position Position { get; }
        bool PreFlightCheckCompleted { get; }

    }
}
