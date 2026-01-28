using System;
using System.Collections.Generic;
using System.Linq;
using EntitiesLayer;

namespace DataAccessLayer.Repositories
{
    public class FotoRepository //Ana Bilić
    {
        public List<Fotografije> GetByDogadajId(int dogadajId)
        {
            using (var context = new PlanitModel())
            {
                return context.Fotografijes
                    .Where(f => f.Dogadaj_id == dogadajId)
                    .ToList();
            }
        }

        public bool Add(Fotografije foto)
        {
            using (var context = new PlanitModel())
            {
                context.Fotografijes.Add(foto);
                return context.SaveChanges() > 0;
            }
        }

        public bool Delete(int fotoId)
        {
            using (var context = new PlanitModel())
            {
                var foto = context.Fotografijes.Find(fotoId);
                if (foto != null)
                {
                    context.Fotografijes.Remove(foto);
                    return context.SaveChanges() > 0;
                }
                return false;
            }
        }

        public Fotografije GetById(int fotoId)
        {
            using (var context = new PlanitModel())
            {
                return context.Fotografijes.Find(fotoId);
            }
        }
    }
}