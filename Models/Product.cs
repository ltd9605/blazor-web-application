using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _3123410084_LeTienDuc_BLAZOR.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        [StringLength(200, ErrorMessage = "Tên sản phẩm tối đa 200 ký tự")]
        [Display(Name = "Tên sản phẩm")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Mô tả chi tiết")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn hoặc nhập danh mục")]
        [StringLength(100)]
        [Display(Name = "Danh mục")]
        public string Category { get; set; } = "Linh kiện";

        [Required(ErrorMessage = "Giá bán không được để trống")]
        [Range(1000, 100000000, ErrorMessage = "Giá sản phẩm từ 1,000 đ đến 100,000,000 đ")]
        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Giá bán (VNĐ)")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Số lượng tồn kho không được để trống")]
        [Range(0, 100000, ErrorMessage = "Số lượng tồn kho từ 0 đến 100,000")]
        [Display(Name = "Tồn kho")]
        public int Stock { get; set; }

        [Display(Name = "Hình ảnh sản phẩm")]
        public string ImageUrl { get; set; } = "https://images.unsplash.com/photo-1518770660439-4636190af475?w=500";

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

