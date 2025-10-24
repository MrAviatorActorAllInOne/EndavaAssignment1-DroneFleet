using DroneFleetProj.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Services
{
    internal class PhotoCaptureService : IPhotoCaptureService
    {
        public Task TakePhotoAsync(SurveyDrone d, CancellationToken ct = default)
        {
            if (!d.IsAirborne)
            {
                Console.WriteLine($"⚠️ [{d.Id}] Cannot take photo while on the ground. Please take off first.");
                return Task.CompletedTask;
            }

            var photo = new Photo(Guid.NewGuid()) { TakenAtUtc = DateTimeOffset.UtcNow };
            d.PhotosInternal.Add(photo);

            Console.WriteLine($"📸 [{d.Id}] Photo captured with ID {photo.Id} at {photo.TakenAtUtc:O}");
            return Task.CompletedTask;
        }

        public IReadOnlyList<Guid> GetPhotoIdsBetween(SurveyDrone d, DateTimeOffset startUtc, DateTimeOffset endUtc)
        {
            if (endUtc < startUtc) throw new ArgumentException("endUtc must be >= startUtc");

            Console.WriteLine($"🔍 [{d.Id}] Searching for photos between {startUtc:O} and {endUtc:O}...");
            var ids = d.PhotosInternal
                .Where(p => p.TakenAtUtc >= startUtc && p.TakenAtUtc <= endUtc)
                .Select(p => p.Id)
                .ToList();

            if (ids.Count == 0) Console.WriteLine($"⚠️ [{d.Id}] No photos found in this range.");
            else
            {
                Console.WriteLine($"✅ [{d.Id}] Found {ids.Count} photos in the given time range:");
                foreach (var id in ids) Console.WriteLine($"   • Photo ID: {id}");
            }
            return ids;
        }

        public int GetPhotoCountForSession(SurveyDrone d, DateTimeOffset takeoffUtc, DateTimeOffset landingUtc)
        {
            Console.WriteLine($"📊 [{d.Id}] Checking photo count for session ({takeoffUtc:O} → {landingUtc:O})...");
            var count = d.PhotosInternal.Count(p => p.TakenAtUtc >= takeoffUtc && p.TakenAtUtc <= landingUtc);
            Console.WriteLine($"✅ [{d.Id}] Photos taken during this session: {count}");
            return count;
        }

        public IReadOnlyList<(DateTimeOffset TakeoffUtc, DateTimeOffset LandingUtc, int Count)> GetPhotoGalleryCountsBySession(SurveyDrone d)
        {
            Console.WriteLine($"📂 [{d.Id}] Generating photo gallery summary for all sessions...");

            if (!d.SessionsInternal.Any())
            {
                Console.WriteLine($"⚠️ [{d.Id}] No recorded flight sessions found.");
                return Array.Empty<(DateTimeOffset, DateTimeOffset, int)>();
            }

            var result = new List<(DateTimeOffset, DateTimeOffset, int)>();
            int total = 0;

            foreach (var s in d.SessionsInternal)
            {
                int cnt = d.PhotosInternal.Count(p => p.TakenAtUtc >= s.TakeoffUtc && p.TakenAtUtc <= s.LandingUtc);
                total += cnt;
                Console.WriteLine($"🗓️ Session: {s.TakeoffUtc:O} → {s.LandingUtc:O}");
                Console.WriteLine($"   Photos taken: {cnt}");
                result.Add((s.TakeoffUtc, s.LandingUtc, cnt));
            }

            Console.WriteLine($"📈 [{d.Id}] Summary complete. Total sessions: {d.SessionsInternal.Count}, Total photos: {total}");
            return result;
        }
    }
}
