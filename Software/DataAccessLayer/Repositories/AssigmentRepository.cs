using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using EntitiesLayer;

namespace DataAccessLayer.Repositories
{
    public class AssigmentRepository : Repository<Zaduzenje> //Marina Jendrašić
    {
        public AssigmentRepository() : base(new PlanitModel()) { }

        public override int Update(Zaduzenje entity, bool saveChanges = true)
        {
            var existing = Entities.SingleOrDefault(z => z.Zaduzenje_id == entity.Zaduzenje_id);
            if (existing != null)
            {
                existing.Opis = entity.Opis;
                existing.Odgovorna_osoba = entity.Odgovorna_osoba;
                existing.Dogadaj_id = entity.Dogadaj_id;

                if (saveChanges) return SaveChanges();
            }
            return 0;
        }

        public IQueryable<Zaduzenje> GetByDogadaj(int dogadajId)
        {
            return Entities.Where(z => z.Dogadaj_id == dogadajId);
        }
    }
}
