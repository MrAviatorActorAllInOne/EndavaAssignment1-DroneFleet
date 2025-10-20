using DroneFleetProj.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Models
{
    internal class SurveyDrone : DroneBase, IDrone, INavigable, IPhotoCapture
    {
        private List<Photo> photos = new List<Photo>();
        public List<Photo> Photos { get; private set; }

        private readonly List<(DateTimeOffset TakeoffUtc, DateTimeOffset LandingUtc)> sessions =
            new List<(DateTimeOffset, DateTimeOffset)>();

        private DateTimeOffset? currentTakeoffUtc;
        public SurveyDrone(string id, string model) : base(id, model)
        {
            var newPhotoId = Guid.NewGuid();
            var newPhoto = new Photo(newPhotoId)
            {
                TakenAtUtc = DateTimeOffset.UtcNow
            };
            photos.Add(newPhoto);
        }

        public void TakePhoto()
        {
            if (!IsAirborne)
            {
                Console.WriteLine($"⚠️ [{Id}] Cannot take photo while on the ground. Please take off first.");
                return;
            }

            var newPhotoId = Guid.NewGuid();
            var newPhoto = new Photo(newPhotoId)
            {
                TakenAtUtc = DateTimeOffset.UtcNow
            };
            photos.Add(newPhoto);

            Console.WriteLine($"📸 [{Id}] Photo captured with ID {newPhoto.Id} at {newPhoto.TakenAtUtc:O}");
        }
        public override async Task TakeOff()
        {
            await base.TakeOff();
            currentTakeoffUtc = DateTimeOffset.UtcNow;
        }

        public override async Task Land()
        {
            await base.Land();
            if (currentTakeoffUtc.HasValue)
            {
                var landingUtc = DateTimeOffset.UtcNow;
                sessions.Add((currentTakeoffUtc.Value, landingUtc));
                currentTakeoffUtc = null;
            }
        }

        public async Task Navigate(float latitude, float longitude)
        {
            Console.WriteLine($"{Id} initiating navigation sequence...");

            if (!IsAirborne)
                throw new DroneNotAirborneException(Id);

            if (latitude != 0 && longitude != 0)
            {
                await AscendOrDescendAsync(latitude, longitude);
            }
            else if (latitude != 0)
            {
                await NavigateVerticallyAsync(latitude);
            }
            else if (longitude != 0)
            {
                await NavigateHorizontallyAsync(longitude);
            }
            else
            {
                Console.WriteLine($"{Id} is already at the current coordinates. No navigation needed.");
            }

            Console.WriteLine($"{Id} navigation complete.");
        }

        public async Task NavigateHorizontallyAsync(double longitude)
        {
            Console.WriteLine($"Navigating horizontally by {longitude:F6} degrees...");

            double increment = longitude / NavigationDurationSeconds;

            for (int i = 1; i <= NavigationDurationSeconds; i++)
            {
                await Task.Delay(1000);
                Position = new Position(Position.Latitude, Position.Longitude + increment);
                Console.WriteLine($"[{i}s] Moving horizontally... Current position: ({Position.Latitude:F6}, {Position.Longitude:F6})");
            }

            Console.WriteLine($"Horizontal navigation complete. Final position: ({Position.Latitude:F6}, {Position.Longitude:F6})");
        }

        public async Task NavigateVerticallyAsync(double latitude)
        {
            Console.WriteLine($"Navigating vertically by {latitude:F6} degrees...");

            double increment = latitude / NavigationDurationSeconds;

            for (int i = 1; i <= NavigationDurationSeconds; i++)
            {
                await Task.Delay(1000);
                Position = new Position(Position.Latitude + increment, Position.Longitude);
                Console.WriteLine($"[{i}s] Moving vertically... Current position: ({Position.Latitude:F6}, {Position.Longitude:F6})");
            }

            Console.WriteLine($"Vertical navigation complete. Final position: ({Position.Latitude:F6}, {Position.Longitude:F6})");
        }

        public async Task AscendOrDescendAsync(double latitude, double longitude)
        {
            Console.WriteLine($"Navigating diagonally (lat {latitude:F6}, long {longitude:F6})...");

            double pathLength = Math.Sqrt(latitude * latitude + longitude * longitude);
            double latIncrement = latitude / NavigationDurationSeconds;
            double longIncrement = longitude / NavigationDurationSeconds;

            for (int i = 1; i <= NavigationDurationSeconds; i++)
            {
                await Task.Delay(1000);
                Position = new Position(Position.Latitude + latIncrement, Position.Longitude + longIncrement);
                Console.WriteLine($"[{i}s] Moving diagonally... Current position: ({Position.Latitude:F6}, {Position.Longitude:F6})");
            }

            Console.WriteLine($"Diagonal navigation complete. Traveled {pathLength:F6}° total distance.");
        }

        public void GetPhotoIdsBetween(DateTimeOffset startUtc, DateTimeOffset endUtc)
        {
            if (endUtc < startUtc)
                throw new ArgumentException("endUtc must be >= startUtc");

            Console.WriteLine($"🔍 [{Id}] Searching for photos between {startUtc:O} and {endUtc:O}...");

            var found = photos
                .Where(p => p.TakenAtUtc >= startUtc && p.TakenAtUtc <= endUtc)
                .Select(p => p.Id)
                .ToList();

            if (found.Count == 0)
            {
                Console.WriteLine($"⚠️ [{Id}] No photos found in this range.");
            }
            else
            {
                Console.WriteLine($"✅ [{Id}] Found {found.Count} photos in the given time range:");
                foreach (var id in found)
                    Console.WriteLine($"   • Photo ID: {id}");
            }
        }

        public void GetPhotoCountForSession(DateTimeOffset takeoffUtc, DateTimeOffset landingUtc)
        {
            Console.WriteLine($"📊 [{Id}] Checking photo count for session ({takeoffUtc:O} → {landingUtc:O})...");

            int count = photos.Count(p => p.TakenAtUtc >= takeoffUtc && p.TakenAtUtc <= landingUtc);
            Console.WriteLine($"✅ [{Id}] Photos taken during this session: {count}");
        }

        public void GetPhotoGalleryCountsBySession()
        {
            Console.WriteLine($"📂 [{Id}] Generating photo gallery summary for all sessions...");

            if (!sessions.Any())
            {
                Console.WriteLine($"⚠️ [{Id}] No recorded flight sessions found.");
                return;
            }

            int totalPhotos = 0;
            foreach (var session in sessions)
            {
                int count = photos.Count(p => p.TakenAtUtc >= session.TakeoffUtc && p.TakenAtUtc <= session.LandingUtc);
                totalPhotos += count;

                Console.WriteLine($"🗓️ Session: {session.TakeoffUtc:O} → {session.LandingUtc:O}");
                Console.WriteLine($"   Photos taken: {count}");
            }

            Console.WriteLine($"📈 [{Id}] Summary complete. Total sessions: {sessions.Count}, Total photos: {totalPhotos}");
        }
    }
}
