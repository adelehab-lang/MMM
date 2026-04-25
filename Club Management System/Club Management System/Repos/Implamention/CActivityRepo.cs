using Club_Management_System.Models;
using Club_Management_System.Repos.Interfaes;

namespace Club_Management_System.Repos.Implamention
{
    public class CActivityRepo : ICActivity
    {
        private readonly DContextes _context;
        public CActivityRepo(DContextes context)
        {
            _context = context;
        }
        public void AddActivity(CActivity activity)
        {
            _context.CActivities.Add(activity);
            _context.SaveChanges();
        }
        public void DeleteActivity(int id)
        {
            _context.CActivities.Remove(_context.CActivities.Find(id));
            _context.SaveChanges();
        }
        public CActivity GetActivityById(int id) => _context.CActivities.Find(id);
        public List<CActivity> GetAllActivities() => _context.CActivities.ToList();
        public void UpdateActivity(CActivity activity)
        {
            _context.CActivities.Update(activity);
            _context.SaveChanges();
        }
    }
}
