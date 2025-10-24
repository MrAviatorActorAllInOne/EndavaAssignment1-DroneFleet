using DroneFleetProj.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Services
{
    public interface ICapabilityResolver
    {
        IPhotoCapture? GetPhotoCapture(IDrone drone);
        ICargoCarrier? GetCargoCarrier(IDrone drone);
    }
}
