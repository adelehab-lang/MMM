using Club_Management_System.Models;
using Club_Management_System.Repos.Interfaes;

namespace Club_Management_System.Repos.Implamention
{
    public class RegistrationRepo : IRegistration
    {
        private readonly DContextes _context;
        public RegistrationRepo(DContextes context)
        {
            _context = context;
        }
        public void AddRegistration(Registration registration)
        {
            _context.Registrations.Add(registration);
            _context.SaveChanges();
        }

        public void DeleteRegistration(int id)
        {
            _context.Registrations.Remove(_context.Registrations.Find(id));
            _context.SaveChanges();
        }

        public List<Registration> GetAllRegistrations() => _context.Registrations.ToList();
        public Registration GetRegistrationById(int id) => _context.Registrations.Find(id);
        public void UpdateRegistration(Registration registration)
        {
            _context.Registrations.Update(registration);
            _context.SaveChanges();
        }
    }
}
