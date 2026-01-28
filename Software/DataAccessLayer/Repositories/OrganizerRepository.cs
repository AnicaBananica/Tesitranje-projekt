using System.Linq;
using EntitiesLayer;

namespace DataAccessLayer.Repositories
{
    public class OrganizerRepository //Ana Bilić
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

        public bool UpdateUsername(int organizatorId, string newUsername)
        {
            using (var context = new PlanitModel())
            {
                var user = context.Organizators.Find(organizatorId);
                if (user != null)
                {
                    user.Korisnicko_ime = newUsername;
                    return context.SaveChanges() > 0;
                }
                return false;
            }
        }

        public bool DeleteOrganizator(int organizatorId)
        {
            using (var context = new PlanitModel())
            {
                var user = context.Organizators.Find(organizatorId);
                if (user != null)
                {
                    var events = context.Dogadajs.Where(d => d.Organizator_id == organizatorId).ToList();
                    foreach (var evt in events)
                    {
                        var osvrts = context.Osvrts.Where(o => o.Dogadaj_id == evt.Dogadaj_id).ToList();
                        context.Osvrts.RemoveRange(osvrts);

                        var photos = context.Fotografijes.Where(f => f.Dogadaj_id == evt.Dogadaj_id).ToList();
                        context.Fotografijes.RemoveRange(photos);
                    }
                    context.Dogadajs.RemoveRange(events);

                    context.Organizators.Remove(user);
                    return context.SaveChanges() > 0;
                }
                return false;
            }
        }
    }
}