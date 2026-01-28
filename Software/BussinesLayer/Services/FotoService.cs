using System;
using System.Collections.Generic;
using System.IO;
using DataAccessLayer.Repositories;
using EntitiesLayer;

namespace BussinesLayer.Services
{
    public class FotografijeService
    {
        private readonly FotografijeRepository _repository;
        private readonly string _photoFolder;

        public FotografijeService()
        {
            _repository = new FotografijeRepository();
            _photoFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Photos");

            if (!Directory.Exists(_photoFolder))
            {
                Directory.CreateDirectory(_photoFolder);
            }
        }

        public List<Fotografije> GetByDogadajId(int dogadajId)
        {
            return _repository.GetByDogadajId(dogadajId);
        }

        public bool AddPhoto(int dogadajId, string sourceFilePath)
        {
            try
            {
                string fileName = $"{dogadajId}_{DateTime.Now:yyyyMMddHHmmss}_{Path.GetFileName(sourceFilePath)}";
                string destinationPath = Path.Combine(_photoFolder, fileName);

                File.Copy(sourceFilePath, destinationPath, true);

                var foto = new Fotografije
                {
                    URL = destinationPath,
                    Datum_upload = DateTime.Now,
                    Dogadaj_id = dogadajId
                };

                return _repository.Add(foto);
            }
            catch
            {
                return false;
            }
        }

        public bool DeletePhoto(int fotoId)
        {
            return _repository.Delete(fotoId);
        }
    }
}