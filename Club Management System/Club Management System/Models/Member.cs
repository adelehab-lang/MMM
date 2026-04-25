using System.ComponentModel.DataAnnotations;

namespace Club_Management_System.Models
{
    public class Member
    {
            public int Id { get; set; }

            [Required(ErrorMessage = "الاسم مطلوب")]
            public string Name { get; set; }

            [Required(ErrorMessage = "رقم التليفون مطلوب")]
            [StringLength(11, MinimumLength = 11, ErrorMessage = "رقم التليفون لازم يكون 11 رقم")]
            [RegularExpression(@"^01[0125][0-9]{8}$", ErrorMessage = "رقم التليفون غير صحيح")]
            public string Phone { get; set; }

            public List<Registration> Registrations { get; set; }
        
    }
}

