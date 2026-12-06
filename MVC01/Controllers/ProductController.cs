using Microsoft.AspNetCore.Mvc;
using MVC01.Models;
using System.Security.Cryptography.X509Certificates;

namespace MVC01.Controllers
{
   // [Route("[controller]/youssef/[action]")]  //Must put the name youssef
    public class ProductsController : Controller

    {
        [HttpGet]// kda kda huwa default

        public Product GetProductByID(int id)
        {
            return new Product() { Id = 20, Name = "Koshari", Price = 45 };
        }
        [HttpGet]
        //base url/Products/GetProduct
        //  public List<Product> GetProduct()
        //  {
        //
        //      return new List<Product>() {
        //       new Product() {Id = 1,Name = "Iphone 14",Price = 25000 },
        //
        //      new Product() {Id = 2,Name = "Iphone 15",Price = 47000 },
        //
        //
        //      new Product() {Id = 3,Name = "Iphone 16",Price = 56000 }
        //
        //      };


        public JsonResult GetProduct()
        {

            return new JsonResult(new List<Product> {
                     new Product() {Id = 1,Name = "Iphone 14",Price = 25000 },

                  new Product() {Id = 2,Name = "Iphone 15",Price = 47000 },


                   new Product() {Id = 3,Name = "Iphone 16",Price = 56000 }

                  });
        }

        [HttpGet]
       // [HttpGet("joo")] //dh b3mlha lw m5li attribute controller only attribute
                public ViewResult Index()
        {

            return new ViewResult();
        }

        public FileContentResult DownloadImage()
        {
            var bytes = System.IO.File.ReadAllBytes("wwwroot/files/assignment 02.jpg");
            return new FileContentResult(bytes,"application/txt");

        }

        public RedirectResult RedirectUrl()
        {

            return new RedirectResult("Http://www.google.com");


        }
        public RedirectToActionResult RedirectToAction()

        {

            return  RedirectToAction("RedirectUrl", "Products", null);
        }

    }
    }
