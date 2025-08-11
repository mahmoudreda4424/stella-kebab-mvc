using System.ComponentModel.DataAnnotations;

namespace stella_kebab_mvc.Models
{
    public class LoyaltyCard
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "رقم الكارت مطلوب")]
        [StringLength(20, ErrorMessage = "رقم الكارت لا يمكن أن يزيد عن 20 حرف")]
        public string CardNumber { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "النقاط يجب أن تكون رقم موجب")]
        public int Points { get; set; }

        [Required(ErrorMessage = "مطلوب تحديد المستخدم")]
        public int UserId { get; set; }

        // علاقة بالمستخدم
        public User User { get; set; }
    }
}
