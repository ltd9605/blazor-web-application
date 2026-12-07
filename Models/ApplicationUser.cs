using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace _3123410084_LeTienDuc_BLAZOR.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Display(Name = "Họ và tên")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Địa chỉ")]
        [StringLength(255)]
        public string Address { get; set; } = string.Empty;

        [Display(Name = "Ngày tạo tài khoản")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

