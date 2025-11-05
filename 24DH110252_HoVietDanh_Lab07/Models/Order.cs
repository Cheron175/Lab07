using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace _24DH110252_HoVietDanh_Lab07.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Display(Name = "Ngày đặt hàng")]
        public DateTime OrderDate { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "Tên khách hàng")]
        public string CustomerName { get; set; }

        [Required, StringLength(200)]
        [Display(Name = "Địa chỉ giao hàng")]
        public string Address { get; set; }

        [StringLength(20)]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; }

        [Display(Name = "Tổng tiền")]
        public decimal TotalAmount { get; set; }

        //Navigation 
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
    }
}