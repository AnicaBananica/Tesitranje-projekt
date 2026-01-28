using System.Collections.Generic;
using DataAccessLayer.Repositories;
using EntitiesLayer;

namespace BussinesLayer.Services
{
    public class OverviewService //Ana Bilić
    {
        private readonly OverviewRepository _repository;

        public OverviewService()
        {
            _repository = new OverviewRepository();
        }

        public Osvrt GetByDogadajId(int dogadajId)
        {
            return _repository.GetSingleByDogadajId(dogadajId);
        }

        public List<Osvrt> GetAllByDogadajId(int dogadajId)
        {
            return _repository.GetByDogadajId(dogadajId);
        }

        public bool AddOrUpdate(int dogadajId, string opis)
        {
            var existing = _repository.GetSingleByDogadajId(dogadajId);

            if (existing != null)
            {
                existing.Opis = opis;
                return _repository.Update(existing);
            }
            else
            {
                var newOsvrt = new Osvrt
                {
                    Opis = opis,
                    Dogadaj_id = dogadajId
                };
                return _repository.Add(newOsvrt);
            }
        }

        public bool Delete(int osvrtId)
        {
            return _repository.Delete(osvrtId);
        }
    }
}