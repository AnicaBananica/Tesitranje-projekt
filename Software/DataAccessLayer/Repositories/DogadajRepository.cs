using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.EntityRepositories;
using EntitiesLayer;

namespace DataAccessLayer.Repositories
{
    public class DogadajRepository : Repository<Dogadaj>
    {
        public DogadajRepository() : base(new PlanitModel())
        {
        }

        public override int Update(Dogadaj entity, bool saveChanges = true)
        {
           var dogadaj= Entities.Find(entity.Dogadaj_id);
            if (dogadaj != null) { 
                dogadaj.Lokacija=entity.Lokacija;
                dogadaj.Kategorija=entity.Kategorija;
                dogadaj.Datum=entity.Datum;
                dogadaj.Naziv=entity.Naziv;
                dogadaj.Vrijeme=entity.Vrijeme;
                if (saveChanges)
                {
                    return SaveChanges();
                }
                else
                {
                    return 0;
                }
            }
            else
            {
                return 0;
            }
        }

        public IQueryable<Dogadaj> GetDogadjajById(int dogadjajId)
        {
            var query=from d in Entities
                where d.Dogadaj_id==dogadjajId
                select d;
            return query;
        }

        public IQueryable<Dogadaj> GetDogadjajiByOrganiser(int organizerID)
        {
            var query = from d in Entities
                        where d.Organizator_id == organizerID
                        select d;
            return query;
        }
        public IQueryable<Dogadaj> GetPastDogadjajiByOrganizer(int organizerId)
        {
            var query = from d in Entities
                        where d.Organizator_id == organizerId && d.Datum < DateTime.Now
                        orderby d.Datum descending
                        select d;
            return query;
        }

        public IQueryable<Dogadaj> GetFutureDogadjajiByOrganizer(int organizerId)
        {
            var query = from d in Entities
                        where d.Organizator_id == organizerId && d.Datum >= DateTime.Now
                        orderby d.Datum ascending
                        select d;
            return query;
        }

    }
}
