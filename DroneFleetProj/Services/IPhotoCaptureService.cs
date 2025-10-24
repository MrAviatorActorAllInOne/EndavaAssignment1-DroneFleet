using DroneFleetProj.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Services
{
    public interface IPhotoCaptureService
    {
        Task TakePhotoAsync(SurveyDrone drone, CancellationToken ct = default);
        IReadOnlyList<Guid> GetPhotoIdsBetween(SurveyDrone drone, DateTimeOffset startUtc, DateTimeOffset endUtc);
        int GetPhotoCountForSession(SurveyDrone drone, DateTimeOffset takeoffUtc, DateTimeOffset landingUtc);
        IReadOnlyList<(DateTimeOffset TakeoffUtc, DateTimeOffset LandingUtc, int Count)> GetPhotoGalleryCountsBySession(SurveyDrone drone);
    }
}
