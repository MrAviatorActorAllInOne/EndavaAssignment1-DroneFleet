using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Models
{
    internal class SurveyDrone : DroneBase, IDrone
    {
        private List<Photo> photos = new List<Photo>();
        public List<Photo> Photos { get; private set; }
        public SurveyDrone(string id, string model) : base(id, model)
        {    
        }

        public void TakePhoto()
        {
            var newPhotoId = Guid.NewGuid();
            var newPhoto = new Photo(newPhotoId);
            photos.Add(newPhoto);
        }
    }
}
