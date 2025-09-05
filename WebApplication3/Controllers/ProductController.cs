using System;
using System.Data.Entity;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    public class ProductController : Controller
    {
            // GET: Product
            public ActionResult Index(int categoryId = 1)
            {
                ESHOP_DBEntities dbContext = new ESHOP_DBEntities();
                List<Product> Listproducts = dbContext.Product
                                            .Include(cat => cat.Category)
                                            .Where(pro => pro.CatId == categoryId).ToList();
                return View(Listproducts);
            }
            public ActionResult Details(int id)
            {
                ESHOP_DBEntities dBContext = new ESHOP_DBEntities();
                Product product = dBContext.Product.Include(cat=>cat.Category).FirstOrDefault(x => x.ProId == id);
                return View(product);
            }
        }

    }