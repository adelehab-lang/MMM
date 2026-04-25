using Club_Management_System.Models;

namespace Club_Management_System.Repos.Interfaes
{
    public interface IRegistration
    {
        List<Registration> GetAllRegistrations();
        Registration GetRegistrationById(int id);
        void AddRegistration(Registration registration);
        void UpdateRegistration(Registration registration);
        void DeleteRegistration(int id);
    }
}
