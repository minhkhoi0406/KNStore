using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebApplication3.Models
{
    public class HomeModel 
    {
        // GET: HomeModel

        public List<Product> listproducts { get; set; }
        public List<Product_Category> listcategory { get; set; }
  
        
    }
}