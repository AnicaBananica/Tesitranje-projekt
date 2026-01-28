using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.Repositories;
using EntitiesLayer;

namespace BusinessLogicLayer
{
    public class DogadajServices //Marina Jendrašić
    {

        public List<Dogadaj> GetDogadajiByOrganizer(int organizerId)
        {
            using (var repo = new EventRepository())
            {
                return repo.GetDogadjajiByOrganiser(organizerId).ToList();
            }
        }

        public Dogadaj GetDogadajById(int dogadajId)
        {
            using (var repo = new EventRepository())
            {
                return repo.GetDogadjajById(dogadajId).FirstOrDefault();
            }
        }

        public bool AddDogadaj(Dogadaj dogadaj)
        {
            bool isSuccessful = false;
            using (var repo = new EventRepository())
            {
                int affectedRows = repo.Add(dogadaj);
                isSuccessful = affectedRows > 0;
            }
            return isSuccessful;
        }

        public bool UpdateDogadaj(Dogadaj dogadaj)
        {
            bool isSuccessful = false;
            using (var repo = new EventRepository())
            {
                int affectedRows = repo.Update(dogadaj);
                isSuccessful = affectedRows > 0;
            }
            return isSuccessful;
        }

        public bool RemoveDogadaj(Dogadaj dogadaj)
        {
            bool isSuccessful = false;
            if (dogadaj != null)
            {
                using (var repo = new EventRepository())
                {
                    int affectedRows = repo.Remove(dogadaj);
                    isSuccessful = affectedRows > 0;
                }
            }
            return isSuccessful;
        }

        public List<Dogadaj> GetPastDogadjajiByOrganizer(int organizerId)
        {
            using (var repo = new EventRepository())
            {
                return repo.GetPastDogadjajiByOrganizer(organizerId).ToList();
            }
        }

        public List<Dogadaj> GetFutureDogadjajiByOrganizer(int organizerId)
        {
            using (var repo = new EventRepository())
            {
                return repo.GetFutureDogadjajiByOrganizer(organizerId).ToList();
            }
        }
    }
}