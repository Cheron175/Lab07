using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace _24DH110252_HoVietDanh_Lab07.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required, StringLength(100)]
        [Display(Name = "Tên sản phẩm")]
        public string Name { get; set; }
        [StringLength(500)]
        [Display(Name = "Mô tả")]
        public string Description { get; set; }
        [Required]
        [Display(Name = "Giá")]
        public decimal Price { get; set; }
        [StringLength(255)]
        [Display(Name = "Ảnh sản phẩm")]
        public string Image { get; set; } // lưu tên file ảnh
    }
}