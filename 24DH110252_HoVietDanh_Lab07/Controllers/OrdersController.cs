using _24DH110252_HoVietDanh_Lab07.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace _24DH110252_HoVietDanh_Lab07.Controllers
{
    public class OrdersController : Controller
    {
        private AppDbContext db = new AppDbContext();

        public ActionResult Index()
        {
            var orders = db.Orders.OrderByDescending(o => o.OrderDate).ToList();
            return View(orders);
        }
        public ActionResult Details(int id)
        {
            var order = db.Orders.Include("OrderDetails.Product").FirstOrDefault(o=>o.Id == id);
            if (order == null)
            {
                return HttpNotFound();
            }
            return View(order);
        }
    }
}