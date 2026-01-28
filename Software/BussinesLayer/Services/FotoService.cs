using System;
using System.Collections.Generic;
using System.IO;
using DataAccessLayer.Repositories;
using EntitiesLayer;

namespace BussinesLayer.Services
{
    public class FotoService
    {
        private readonly FotoRepository _repository;
        private readonly string _photoFolder;

        public FotoService()
        {
            _repository = new FotoRepository();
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

        public string GetFullPath(string relativePath)
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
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
                    URL = Path.Combine("Photos", fileName),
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
            var foto = _repository.GetById(fotoId);

            if (foto != null)
            {
                string fullPath = GetFullPath(foto.URL);

                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }

                return _repository.Delete(fotoId);
            }

            return false;
        }
    }
}