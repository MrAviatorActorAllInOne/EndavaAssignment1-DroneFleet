using DroneFleetProj.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Services
{
    internal interface ISessionTracker
    {
        void RecordTakeoff(IDrone drone, DateTimeOffset takeoffUtc);
        void RecordLanding(IDrone drone, DateTimeOffset landingUtc);
    }
}
