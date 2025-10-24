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
    public class NavigationService : INavigationService
    {
        private readonly DroneOperationOptions _opt;
        public NavigationService(DroneOperationOptions opt) => _opt = opt;

        public async Task NavigateAsync(IDrone d, double latitude, double longitude, CancellationToken ct = default)
        {
            Console.WriteLine($"{d.Id} initiating navigation sequence...");

            if (!d.IsAirborne)
                throw new DroneNotAirborneException(d.Id);

            if (latitude != 0 && longitude != 0)
                await NavigateDiagonallyAsync(d, latitude, longitude, ct);
            else if (latitude != 0)
                await NavigateVerticallyAsync(d, latitude, ct);
            else if (longitude != 0)
                await NavigateHorizontallyAsync(d, longitude, ct);
            else
                Console.WriteLine($"{d.Id} is already at the current coordinates. No navigation needed.");

            Console.WriteLine($"{d.Id} navigation complete.");
        }

        public async Task NavigateHorizontallyAsync(IDrone d, double longitude, CancellationToken ct = default)
        {
            Console.WriteLine($"Navigating horizontally by {longitude:F6} degrees...");
            double increment = longitude / _opt.NavigationDurationSeconds;

            for (int i = 1; i <= _opt.NavigationDurationSeconds; i++)
            {
                ct.ThrowIfCancellationRequested();
                await Task.Delay(1000, ct);
                (d as DroneBase)!.Position = new(d.Position.Latitude, d.Position.Longitude + increment);
                Console.WriteLine($"[{i}s] Moving horizontally... Current position: ({d.Position.Latitude:F6}, {d.Position.Longitude:F6})");
            }

            Console.WriteLine($"Horizontal navigation complete. Final position: ({d.Position.Latitude:F6}, {d.Position.Longitude:F6})");
        }

        public async Task NavigateVerticallyAsync(IDrone d, double latitude, CancellationToken ct = default)
        {
            Console.WriteLine($"Navigating vertically by {latitude:F6} degrees...");
            double increment = latitude / _opt.NavigationDurationSeconds;

            for (int i = 1; i <= _opt.NavigationDurationSeconds; i++)
            {
                ct.ThrowIfCancellationRequested();
                await Task.Delay(1000, ct);
                (d as DroneBase)!.Position = new(d.Position.Latitude + increment, d.Position.Longitude);
                Console.WriteLine($"[{i}s] Moving vertically... Current position: ({d.Position.Latitude:F6}, {d.Position.Longitude:F6})");
            }

            Console.WriteLine($"Vertical navigation complete. Final position: ({d.Position.Latitude:F6}, {d.Position.Longitude:F6})");
        }

        public async Task NavigateDiagonallyAsync(IDrone d, double latitude, double longitude, CancellationToken ct = default)
        {
            Console.WriteLine($"Navigating diagonally (lat {latitude:F6}, long {longitude:F6})...");

            double pathLength = Math.Sqrt(latitude * latitude + longitude * longitude);
            double latIncrement = latitude / _opt.NavigationDurationSeconds;
            double lonIncrement = longitude / _opt.NavigationDurationSeconds;

            for (int i = 1; i <= _opt.NavigationDurationSeconds; i++)
            {
                ct.ThrowIfCancellationRequested();
                await Task.Delay(1000, ct);
                (d as DroneBase)!.Position = new(d.Position.Latitude + latIncrement, d.Position.Longitude + lonIncrement);
                Console.WriteLine($"[{i}s] Moving diagonally... Current position: ({d.Position.Latitude:F6}, {d.Position.Longitude:F6})");
            }

            Console.WriteLine($"Diagonal navigation complete. Traveled {pathLength:F6}° total distance.");
        }
    }
}
