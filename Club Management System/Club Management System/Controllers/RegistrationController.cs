using Club_Management_System.Models;
using Club_Management_System.Repos.Interfaes;
using Club_Management_System.View_Model;
using Microsoft.AspNetCore.Mvc;

namespace Club_Management_System.Controllers
{
    public class RegistrationController : Controller
    {
        private readonly IRegistration _registration;
        private readonly IMember _member;
        private readonly ICActivity _activity;

        public RegistrationController(IRegistration registration, IMember member, ICActivity activity)
        {
            _registration = registration;
            _member = member;
            _activity = activity;
        }
        public IActionResult Index()
        {
            var registrations = _registration.GetAllRegistrations();
            return View(registrations);
        }
        public IActionResult Details(int id)
        {
            var reg = _registration.GetRegistrationById(id);
            if (reg == null)
            {
                return NotFound();
            }
            return View(reg);
        }
        public IActionResult Create()
        {
            var vm = new RegistrationVM
            {
                members = _member.GetAllMembers(),
                activities = _activity.GetAllActivities(),
                RegistrationDate = DateTime.Now
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(RegistrationVM vm)
        {
            if (ModelState.IsValid)
            {
                var reg = new Registration
                {
                    MemberId = vm.MemberId,
                    ActivityId = vm.ActivityId,
                    RegistrationDate = vm.RegistrationDate
                };
                _registration.AddRegistration(reg);
                return RedirectToAction(nameof(Index));
            }
            return View(vm);
        }


        public IActionResult Edit(int id)
        {
            var reg = _registration.GetRegistrationById(id);
            if (reg == null)
            {
                return NotFound();
            }

            var vm = new RegistrationVM
            {
                RegistrationVMId = reg.Id,
                MemberId = reg.MemberId,
                ActivityId = reg.ActivityId,
                RegistrationDate = reg.RegistrationDate,
                members = _member.GetAllMembers(),
                activities = _activity.GetAllActivities()
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, RegistrationVM vm)
        {
            if (ModelState.IsValid)
            {
                var reg = _registration.GetRegistrationById(id);
                if (reg == null)
                {
                    return NotFound();
                }

                reg.MemberId = vm.MemberId;
                reg.ActivityId = vm.ActivityId;
                reg.RegistrationDate = vm.RegistrationDate;

                _registration.UpdateRegistration(reg);
                return RedirectToAction(nameof(Index));
            }
            return View(vm);
        }

        public IActionResult Delete(int id)
        {
            var reg = _registration.GetRegistrationById(id);
            if (reg == null)
            {
                return NotFound();
            }
            return View(reg);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var reg = _registration.GetRegistrationById(id);
            if (reg != null)
            {
                _registration.DeleteRegistration(id);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

