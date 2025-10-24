using DroneFleetProj.Exceptions;
using DroneFleetProj.Models;
using DroneFleetProj.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Services
{
    internal class DronePreflightService : IDronePreflightService
    {
        private readonly DroneOperationOptions _opt;
        public DronePreflightService(DroneOperationOptions opt) => _opt = opt;

        public Task PreFlightCheckAsync(IDrone d, CancellationToken ct = default)
        {
            if (d.IsAirborne)
                throw new DroneAlreadyAirborneException();

            if (d.BatteryPercentage < _opt.MinBatteryThreshold)
                throw new LowBatteryException();

            (d as DroneBase)!.PreFlightCheckCompleted = true;
            Console.WriteLine($"Pre-flight check successful for {d.Id}. All systems go.");
            return Task.CompletedTask;
        }
    }
}
