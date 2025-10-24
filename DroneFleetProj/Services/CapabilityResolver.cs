using DroneFleetProj.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Services
{
    public class CapabilityResolver : ICapabilityResolver
    {
        private readonly IPhotoCaptureService _photoSvc;
        private readonly ICargoService _cargoSvc;

        public CapabilityResolver(IPhotoCaptureService photoSvc, ICargoService cargoSvc)
        {
            _photoSvc = photoSvc; _cargoSvc = cargoSvc;
        }

        public IPhotoCapture? GetPhotoCapture(IDrone drone)
        {
            if (drone is SurveyDrone sd)
                return new Adapters.PhotoCaptureAdapter(sd, _photoSvc);
            return null;
        }

        public ICargoCarrier? GetCargoCarrier(IDrone drone)
        {
            if (drone is DeliveryDrone dd)
                return new Adapters.CargoCarrierAdapter(dd, _cargoSvc);
            return null;
        }
    }
}
