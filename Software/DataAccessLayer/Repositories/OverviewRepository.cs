using System.Collections.Generic;
using System.Linq;
using EntitiesLayer;

namespace DataAccessLayer.Repositories
{
    public class OverviewRepository //Ana Bilić
    {
        public List<Osvrt> GetByDogadajId(int dogadajId)
        {
            using (var context = new PlanitModel())
            {
                return context.Osvrts
                    .Where(o => o.Dogadaj_id == dogadajId)
                    .ToList();
            }
        }

        public Osvrt GetSingleByDogadajId(int dogadajId)
        {
            using (var context = new PlanitModel())
            {
                return context.Osvrts
                    .FirstOrDefault(o => o.Dogadaj_id == dogadajId);
            }
        }

        public bool Add(Osvrt osvrt)
        {
            using (var context = new PlanitModel())
            {
                context.Osvrts.Add(osvrt);
                return context.SaveChanges() > 0;
            }
        }

        public bool Update(Osvrt osvrt)
        {
            using (var context = new PlanitModel())
            {
                var existing = context.Osvrts.Find(osvrt.ID_osvrta);
                if (existing != null)
                {
                    existing.Opis = osvrt.Opis;
                    return context.SaveChanges() > 0;
                }
                return false;
            }
        }

        public bool Delete(int osvrtId)
        {
            using (var context = new PlanitModel())
            {
                var osvrt = context.Osvrts.Find(osvrtId);
                if (osvrt != null)
                {
                    context.Osvrts.Remove(osvrt);
                    return context.SaveChanges() > 0;
                }
                return false;
            }
        }
    }
}