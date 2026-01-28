using DataAccessLayer.Repositories;
using EntitiesLayer;

namespace BussinesLayer.Services
{
    public class AuthService //Ana Bilić
    {
        private readonly OrganizerRepository _organizatorRepository;

        public AuthService()
        {
            _organizatorRepository = new OrganizerRepository();
        }

        public Organizator Login(string username, string password)
        {
            var organizator = _organizatorRepository.GetByUsername(username);

            if (organizator == null)
                return null;

            if (!PasswordHasher.VerifyPassword(password, organizator.Lozinka))
                return null;

            return organizator;
        }

        public (bool Success, string ErrorMessage) Register(string email, string username, string password)
        {
            if (string.IsNullOrWhiteSpace(email))
                return (false, "Email je obavezan!");

            if (string.IsNullOrWhiteSpace(username))
                return (false, "Korisničko ime je obavezno!");

            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
                return (false, "Lozinka mora imati najmanje 6 znakova!");

            if (_organizatorRepository.UsernameExists(username))
                return (false, "Korisničko ime već postoji!");

            if (_organizatorRepository.EmailExists(email))
                return (false, "Email adresa već postoji!");

            var hashedPassword = PasswordHasher.HashPassword(password);

            var organizator = new Organizator
            {
                Email = email,
                Korisnicko_ime = username,
                Lozinka = hashedPassword
            };

            var success = _organizatorRepository.Add(organizator);

            if (success)
                return (true, null);

            return (false, "Greška prilikom registracije!");
        }
    }
}