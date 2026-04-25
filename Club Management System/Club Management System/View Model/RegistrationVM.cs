using Club_Management_System.Models;

namespace Club_Management_System.View_Model
{
    public class RegistrationVM
    {
        public int RegistrationVMId { get; set; }
        public int MemberId { get; set; }
        public int ActivityId { get; set; }
        public DateTime RegistrationDate { get; set; }
        // Navigation properties
        public Member Member { get; set; }
        public CActivity CActivity { get; set; }
        public List<Member> members { get; set; }
        public List<CActivity> activities { get; set; }
    }
}
