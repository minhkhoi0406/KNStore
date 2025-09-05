using System;
using System.Data.Entity;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication3.Models;
namespace WebApplication3.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index()
        {
            return View();
        }


        public ActionResult huongdan()
        {
            return View();
        }
        public ActionResult gioithieu()
        {
            return View();
        }
        public ActionResult dangnhap()
        {
            return View();
        }

    }
}
