using DroneFleetProj.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Models
{
    public class SurveyDrone : DroneBase, IDrone
    {
        public readonly List<Photo> PhotosInternal = new();
        public List<Photo> Photos { get; private set; }

        internal readonly List<(DateTimeOffset TakeoffUtc, DateTimeOffset LandingUtc)> SessionsInternal = new();
        internal DateTimeOffset? CurrentTakeoffUtc { get; set; }

        public SurveyDrone(string id, string model) : base(id, model)
        {
            var newPhoto = new Photo(Guid.NewGuid()) { TakenAtUtc = DateTimeOffset.UtcNow };
            PhotosInternal.Add(newPhoto);

            Photos = PhotosInternal;
        }
    }
}
