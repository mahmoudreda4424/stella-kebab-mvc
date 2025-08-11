using System.ComponentModel.DataAnnotations;

namespace stella_kebab_mvc.Models
{
    public class MenuItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم الطبق مطلوب")]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500, ErrorMessage = "الوصف لا يجب أن يزيد عن 500 حرف")]
        public string Description { get; set; }

        [Range(0.01, 1000, ErrorMessage = "السعر يجب أن يكون أكبر من صفر")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "التصنيف مطلوب")]
        public string Category { get; set; } // piadine, primi piatti, إلخ

        [Url(ErrorMessage = "رابط الصورة غير صالح")]
        public string ImageUrl { get; set; }

        // علاقة MenuItem مع OrderItem
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    }
}
