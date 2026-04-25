using Club_Management_System.Models;
using Club_Management_System.Repos.Interfaes;
using Microsoft.AspNetCore.Mvc;

namespace Club_Management_System.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMember _memberRepo;
        public MemberController(IMember memberRepo)
        {
            _memberRepo = memberRepo;
        }
        // GET: MemberController
        public IActionResult Index()
        {
            var members = _memberRepo.GetAllMembers();
            return View(members);
        }

        // GET: MemberController/Details/5
        public IActionResult Details(int id)
        {
            var member = _memberRepo.GetMemberById(id);
            if (member == null)
            {
                return NotFound();
            }
            return View(member);
        }

        // GET: MemberController/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: MemberController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Member member)
        {
            if (ModelState.IsValid)
            {
                _memberRepo.AddMember(member);
                return RedirectToAction(nameof(Index));
            }
            var errors = ModelState.Values.SelectMany(v => v.Errors);
            foreach (var error in errors)
            {
                Console.WriteLine(error.ErrorMessage);
            }
            return View(member);
        }

        // GET: MemberController/Edit/5
        public IActionResult Edit(int id)
        {
            var member = _memberRepo.GetMemberById(id);
            if (member == null)
            {
                return NotFound();
            }
            return View(member);
        }

        // POST: MemberController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Member member)
        {
            var existingMember = _memberRepo.GetMemberById(id);
            existingMember.Name = member.Name;
            existingMember.Phone = member.Phone;
            _memberRepo.UpdateMember(existingMember);
            return RedirectToAction(nameof(Index));
        }

        // GET: MemberController/Delete/5
        public IActionResult Delete(int id)
        {
            var member = _memberRepo.GetMemberById(id);
            if (member == null)
            {
                return NotFound();
            }
            return View(member);
        }

        // POST: MemberController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, Member member)
        {
            var existingMember = _memberRepo.GetMemberById(id);
            if (member != null)
            {
                _memberRepo.DeleteMember(id);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
