using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Models
{
    internal class Photo
    {
        public Guid Id { get; set; }
        public DateTimeOffset TakenAtUtc { get; set; }
        public Photo(Guid _id)
        {
            Id = _id;
            TakenAtUtc = DateTimeOffset.UtcNow;
        }
    }
}
