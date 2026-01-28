using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.Repositories;
using EntitiesLayer;

namespace BussinesLayer.Services
{
    public class AssigmentService //Marina Jendrašić
    {
        public List<Zaduzenje> GetZaduzenjaByDogadaj(int dogadajId)
        {
            using (var repo = new AssigmentRepository())
            {
                return repo.GetByDogadaj(dogadajId).ToList();
            }
        }

        public bool AddZaduzenje(Zaduzenje zaduzenje)
        {
            using (var repo = new AssigmentRepository())
            {
                return repo.Add(zaduzenje) > 0;
            }
        }

        public bool UpdateZaduzenje(Zaduzenje zaduzenje)
        {
            using (var repo = new AssigmentRepository())
            {
                return repo.Update(zaduzenje) > 0;
            }
        }

        public bool RemoveZaduzenje(Zaduzenje zaduzenje)
        {
            using (var repo = new AssigmentRepository())
            {
                return repo.Remove(zaduzenje) > 0;
            }
        }
    }
}
