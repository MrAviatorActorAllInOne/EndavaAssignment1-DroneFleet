using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Options
{
    public sealed class DroneOperationOptions
    {
        public double MinBatteryThreshold { get; init; } = 20.0;
        public double MaxBatteryLevel { get; init; } = 100.0;
        public double ChargingDurationSeconds { get; init; } = 5.0;
        public double SafeTakeoffOffset { get; init; } = 0.001;
        public double TakeoffDurationSeconds { get; init; } = 5.0;
        public double NavigationDurationSeconds { get; init; } = 5.0;
    }
}
