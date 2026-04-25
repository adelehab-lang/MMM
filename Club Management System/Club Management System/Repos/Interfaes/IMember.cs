using Club_Management_System.Models;

namespace Club_Management_System.Repos.Interfaes
{
    public interface IMember
    {
        List<Member> GetAllMembers();
        Member GetMemberById(int id);
        void AddMember(Member member);
        void UpdateMember(Member member);
        void DeleteMember(int id);
    }
}
