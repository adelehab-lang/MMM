using Microsoft.AspNetCore.Mvc;
using Club_Management_System.Models;
using Club_Management_System.Repos.Interfaes;
namespace Club_Management_System.Controllers
{
    public class CActivityController : Controller
    {
        private readonly ICActivity _CAti;
        public CActivityController(ICActivity CAti)
        {
            _CAti = CAti;
        }
        public IActionResult Index(string searchString)
        {
            var activities = _CAti.GetAllActivities();

            if (!string.IsNullOrEmpty(searchString))
            {
                activities = activities
                    .Where(a => a.Name.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return View(activities);
        }
        public IActionResult Details(int id)
        {
            var activity = _CAti.GetActivityById(id);
            if (activity == null)
            {
                return NotFound();
            }
            return View(activity);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CActivity cActivity)
        {
            if (ModelState.IsValid)
            {
                _CAti.AddActivity(cActivity);
                return RedirectToAction(nameof(Index));
            }
            return View(cActivity);
        }
        public IActionResult Edit(int id)
        {
            var activity = _CAti.GetActivityById(id);
            if (activity == null)
            {
                return NotFound();
            }
            return View(activity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, CActivity cActivity)
        {
            var existing = _CAti.GetActivityById(id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.Name = cActivity.Name;
            existing.Type = cActivity.Type;
            existing.Date = cActivity.Date;

            _CAti.UpdateActivity(existing);
            return RedirectToAction(nameof(Index));
        }

        
        public IActionResult Delete(int id)
        {
            var activity = _CAti.GetActivityById(id);
            if (activity == null)
            {
                return NotFound();
            }
            return View(activity);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var activity = _CAti.GetActivityById(id);
            if (activity != null)
            {
                _CAti.DeleteActivity(id);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
