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
    internal class DroneFlightService : IDroneFlightService
    {
        private readonly DroneOperationOptions _opt;
        public DroneFlightService(DroneOperationOptions opt) => _opt = opt;

        public async Task TakeOffAsync(IDrone d, CancellationToken ct = default)
        {
            if (!d.PreFlightCheckCompleted)
                throw new PreFlightCheckNotCompletedException(d.Id);

            double increment = _opt.SafeTakeoffOffset / _opt.TakeoffDurationSeconds;

            for (int i = 1; i <= _opt.TakeoffDurationSeconds; i++)
            {
                ct.ThrowIfCancellationRequested();
                await Task.Delay(1000, ct);
                (d as DroneBase)!.Position = new(d.Position.Latitude + increment, d.Position.Longitude);
                Console.WriteLine($"[{i}s] Ascending... Current latitude: {d.Position.Latitude:F6}");
            }

            (d as DroneBase)!.IsAirborne = true;
            Console.WriteLine($"{d.Id} is now airborne. Current position: {d.Position.Latitude:F6}, {d.Position.Longitude:F6}");
        }

        public async Task LandAsync(IDrone d, CancellationToken ct = default)
        {
            if (!d.IsAirborne)
                throw new DroneNotAirborneException(d.Id);

            Console.WriteLine($"{d.Id} beginning landing sequence...");

            double durationSeconds = _opt.TakeoffDurationSeconds;
            double currentLatitude = d.Position.Latitude;
            double decrement = currentLatitude / durationSeconds;

            for (int i = 1; i <= durationSeconds; i++)
            {
                ct.ThrowIfCancellationRequested();
                await Task.Delay(1000, ct);
                currentLatitude -= decrement;
                if (currentLatitude < 0.0) currentLatitude = 0.0;

                (d as DroneBase)!.Position = new(currentLatitude, d.Position.Longitude);
                Console.WriteLine($"[{i}s] Descending... Current latitude: {d.Position.Latitude:F6}");
            }

            (d as DroneBase)!.IsAirborne = false;
            (d as DroneBase)!.PreFlightCheckCompleted = false;
            Console.WriteLine($"{d.Id} has successfully landed at coordinates ({d.Position.Latitude:F6}, {d.Position.Longitude:F6}).");
        }
    }
}
