using _24DH110252_HoVietDanh_Lab07.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace _24DH110252_HoVietDanh_Lab07.Controllers
{
    public class HomeController : Controller
    {
        private AppDbContext db = new AppDbContext();

        public ActionResult Index(int page = 1)
        {
            int totalProducts = db.Products.Count();

            //Số bài viết trên 1 trang
            int pageSize = 4;

            //Tính số trang
            int totalPages = (int)Math.Ceiling((double)totalProducts / pageSize);

            //Giói hạn giá trị page
            if(page < 1) page = 1;
            if(page > totalPages && totalPages > 0) page = totalPages;

            //Lấy dữ liệu cho trang hiện tại
            var products = db.Products
                .OrderByDescending(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            //Truyền dữ phân trang sang View
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(products);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}