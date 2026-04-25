using Club_Management_System.Models;
using Club_Management_System.Repos.Interfaes;

namespace Club_Management_System.Repos.Implamention
{
    public class MemberRepo : IMember
    {
        private readonly DContextes _context;
        public MemberRepo(DContextes context)
        {
            _context = context;
        }
        public void AddMember(Member member)
        {
            _context.Members.Add(member);
            _context.SaveChanges();
        }

        public void DeleteMember(int id)
        {
            _context.Members.Remove(_context.Members.Find(id));
            _context.SaveChanges();
        }

        public List<Member> GetAllMembers() => _context.Members.ToList();

        public Member GetMemberById(int id) => _context.Members.Find(id);

        public void UpdateMember(Member member)
        {
            _context.Members.Update(member);
            _context.SaveChanges();
        }
    }
}
