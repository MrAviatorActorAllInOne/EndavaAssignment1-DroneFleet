using DroneFleetProj.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Services
{
    public interface IDroneFactory
    {
        IDrone Create(DroneKind kind, DroneCreateArgs args);
    }
}
