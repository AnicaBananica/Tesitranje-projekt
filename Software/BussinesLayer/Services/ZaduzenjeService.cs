using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.Repositories;
using EntitiesLayer;

namespace BussinesLayer.Services
{
    public class ZaduzenjeService
    {
        public List<Zaduzenje> GetZaduzenjaByDogadaj(int dogadajId)
        {
            using (var repo = new ZaduzenjeRepository())
            {
                return repo.GetByDogadaj(dogadajId).ToList();
            }
        }

        public bool AddZaduzenje(Zaduzenje zaduzenje)
        {
            using (var repo = new ZaduzenjeRepository())
            {
                return repo.Add(zaduzenje) > 0;
            }
        }

        public bool UpdateZaduzenje(Zaduzenje zaduzenje)
        {
            using (var repo = new ZaduzenjeRepository())
            {
                return repo.Update(zaduzenje) > 0;
            }
        }

        public bool RemoveZaduzenje(Zaduzenje zaduzenje)
        {
            using (var repo = new ZaduzenjeRepository())
            {
                return repo.Remove(zaduzenje) > 0;
            }
        }
    }
}
