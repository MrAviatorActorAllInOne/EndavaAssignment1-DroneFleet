using DroneFleetProj.Models;
using DroneFleetProj.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Adapters
{
    internal class PhotoCaptureAdapter : IPhotoCapture
    {
        private readonly SurveyDrone _drone;
        private readonly IPhotoCaptureService _svc;

        public PhotoCaptureAdapter(SurveyDrone drone, IPhotoCaptureService svc) { _drone = drone; _svc = svc; }

        public void TakePhoto() => _svc.TakePhotoAsync(_drone).GetAwaiter().GetResult();
        public void GetPhotoIdsBetween(DateTimeOffset startUtc, DateTimeOffset endUtc) => _ = _svc.GetPhotoIdsBetween(_drone, startUtc, endUtc);
        public void GetPhotoCountForSession(DateTimeOffset takeoffUtc, DateTimeOffset landingUtc) => _ = _svc.GetPhotoCountForSession(_drone, takeoffUtc, landingUtc);
        public void GetPhotoGalleryCountsBySession() => _ = _svc.GetPhotoGalleryCountsBySession(_drone);
    }
}
