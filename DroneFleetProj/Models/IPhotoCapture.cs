using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Models
{
    internal interface IPhotoCapture
    {
        void TakePhoto();
        void GetPhotoIdsBetween(DateTimeOffset startUtc, DateTimeOffset endUtc);
        void GetPhotoCountForSession(DateTimeOffset takeoffUtc, DateTimeOffset landingUtc);
        void GetPhotoGalleryCountsBySession();


    }
}
