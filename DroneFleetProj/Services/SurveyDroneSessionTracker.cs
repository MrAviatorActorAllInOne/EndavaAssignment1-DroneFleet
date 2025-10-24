using DroneFleetProj.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Services
{
    internal class SurveyDroneSessionTracker : ISessionTracker
    {
        public void RecordTakeoff(IDrone drone, DateTimeOffset takeoffUtc)
        {
            if (drone is SurveyDrone s) s.CurrentTakeoffUtc = takeoffUtc;
        }

        public void RecordLanding(IDrone drone, DateTimeOffset landingUtc)
        {
            if (drone is SurveyDrone s && s.CurrentTakeoffUtc.HasValue)
            {
                s.SessionsInternal.Add((s.CurrentTakeoffUtc.Value, landingUtc));
                s.CurrentTakeoffUtc = null;
            }
        }
    }
}
