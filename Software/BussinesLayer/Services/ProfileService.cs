using DataAccessLayer.Repositories;

namespace BussinesLayer.Services
{
    public class ProfileService //Ana Bilić
    {
        private readonly OrganizerRepository _repository;

        public ProfileService()
        {
            _repository = new OrganizerRepository();
        }

        public bool ChangeUsername(int userId, string newUsername)
        {
            if (string.IsNullOrWhiteSpace(newUsername) || newUsername.Length < 3)
            {
                return false;
            }

            if (_repository.UsernameExists(newUsername))
            {
                return false;
            }

            return _repository.UpdateUsername(userId, newUsername);
        }

        public bool DeleteAccount(int userId)
        {
            return _repository.DeleteOrganizator(userId);
        }
    }
}