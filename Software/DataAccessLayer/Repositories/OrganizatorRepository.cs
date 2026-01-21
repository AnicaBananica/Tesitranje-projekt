using System.Linq;
using EntitiesLayer;

namespace DataAccessLayer.Repositories
{
    public class OrganizatorRepository
    {
        public Organizator GetByUsername(string username)
        {
            using (var context = new PlanitModel())
            {
                return context.Organizators
                    .FirstOrDefault(o => o.Korisnicko_ime == username);
            }
        }

        public Organizator GetByEmail(string email)
        {
            using (var context = new PlanitModel())
            {
                return context.Organizators
                    .FirstOrDefault(o => o.Email == email);
            }
        }

        public bool Add(Organizator organizator)
        {
            using (var context = new PlanitModel())
            {
                context.Organizators.Add(organizator);
                return context.SaveChanges() > 0;
            }
        }

        public bool UsernameExists(string username)
        {
            using (var context = new PlanitModel())
            {
                return context.Organizators.Any(o => o.Korisnicko_ime == username);
            }
        }

        public bool EmailExists(string email)
        {
            using (var context = new PlanitModel())
            {
                return context.Organizators.Any(o => o.Email == email);
            }
        }
    }
}