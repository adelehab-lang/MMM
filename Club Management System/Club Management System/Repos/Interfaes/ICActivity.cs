using Club_Management_System.Models;

namespace Club_Management_System.Repos.Interfaes
{
    public interface ICActivity
    {
        List<CActivity> GetAllActivities();
        CActivity GetActivityById(int id);
        void AddActivity(CActivity activity);
        void UpdateActivity(CActivity activity);
        void DeleteActivity(int id);
    }
}
