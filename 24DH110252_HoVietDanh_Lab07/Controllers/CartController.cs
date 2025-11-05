using _24DH110252_HoVietDanh_Lab07.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace _24DH110252_HoVietDanh_Lab07.Controllers
{
    public class CartController : Controller
    {
        private AppDbContext db = new AppDbContext();

        // Lấy giỏ hàng từ Session 
        private List<CartItem> GetCart()
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                Session["Cart"] = cart;
            }
            return cart;
        }

        // Thêm sản phẩm vào giỏ 
        public ActionResult AddToCart(int id)
        {
            var product = db.Products.Find(id);
            if (product == null)
                return HttpNotFound();

            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductId == id);

            if (item != null)
            {
                item.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.Price,
                    Image = product.Image,
                    Quantity = 1
                });
            }

            return RedirectToAction("Index");
        }
        // Hiển thị giỏ hàng 
        public ActionResult Index()
        {
            var cart = GetCart();
            ViewBag.Total = cart.Sum(i => i.Total);
            return View(cart);
        }
        // Xóa sản phẩm khỏi giỏ 
        public ActionResult Remove(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductId == id);
            if (item != null) cart.Remove(item);
            return RedirectToAction("Index");
        }

        // Cập nhật số lượng 
        [HttpPost]
        public ActionResult UpdateQuantity(int id, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductId == id);
            if (item != null && quantity > 0)
                item.Quantity = quantity;
            return RedirectToAction("Index");
        }

        // Trang tạo đơn hàng (checkout) 
        public ActionResult Checkout()
        {
            var cart = GetCart();
            if (!cart.Any())
                return RedirectToAction("Index", "Home");
            return View(cart);
        }
        // Nhận thông tin khách hàng và lưu đơn hàng 
        [HttpPost]
        public ActionResult Checkout(string CustomerName, string Address, string Phone)
        {
            var cart = GetCart();
            if (!cart.Any()) return RedirectToAction("Index", "Home");

            var order = new Order
            {
                CustomerName = CustomerName,
                Address = Address,
                Phone = Phone,
                OrderDate = DateTime.Now,
                TotalAmount = cart.Sum(i => i.Total)
            };

            db.Orders.Add(order);
            db.SaveChanges();

            foreach (var item in cart)
            {
                var detail = new OrderDetail
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Price
                };
                db.OrderDetails.Add(detail);
            }

            db.SaveChanges();

            Session["Cart"] = null; // Xóa giỏ sau khi đặt hàng 

            TempData["Message"] = "Đặt hàng thành công!";
            return RedirectToAction("Success");
        }
    }
}