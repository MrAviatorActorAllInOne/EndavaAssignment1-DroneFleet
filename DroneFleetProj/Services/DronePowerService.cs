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
    internal class DronePowerService : IDronePowerService
    {
        private readonly DroneOperationOptions _opt;
        public DronePowerService(DroneOperationOptions opt) => _opt = opt;

        public async Task ChargeAsync(IDrone d, CancellationToken ct = default)
        {
            if (d.IsAirborne)
                throw new DroneAirborneChargingException();

            Console.WriteLine($"Charging {d.Id}...");

            double startLevel = d.BatteryPercentage;
            double increment = (_opt.MaxBatteryLevel - startLevel) / _opt.ChargingDurationSeconds;

            for (int i = 1; i <= _opt.ChargingDurationSeconds; i++)
            {
                ct.ThrowIfCancellationRequested();
                await Task.Delay(1000, ct);
                (d as DroneBase)!.BatteryPercentage += increment;

                if (d.BatteryPercentage > _opt.MaxBatteryLevel)
                    (d as DroneBase)!.BatteryPercentage = _opt.MaxBatteryLevel;

                Console.WriteLine($"Battery: {d.BatteryPercentage:F1}%");
            }

            Console.WriteLine($"{d.Id} fully charged.");
        }
    }
}
