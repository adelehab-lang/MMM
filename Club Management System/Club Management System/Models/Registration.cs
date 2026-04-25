using System.Diagnostics;

namespace Club_Management_System.Models
{
    public class Registration
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public int ActivityId { get; set; }
        public DateTime RegistrationDate { get; set; }
        // Navigation properties
        public Member Member { get; set; }
        public CActivity CActivity { get; set; }
    }
}
