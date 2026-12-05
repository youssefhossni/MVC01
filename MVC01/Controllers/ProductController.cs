using Microsoft.AspNetCore.Mvc;
using MVC01.Models;

namespace MVC01.Controllers
{
    public class ProductsController : Controller

    {
        [HttpGet]// kda kda huwa default

        public Product GetProductByID(int id)
        {
            return new Product() { Id = 20, Name = "Koshari", Price = 45 };
        }
        [HttpGet]
        //base url/Products/GetProduct
        public List<Product> GetProduct()
        {

            return new List<Product>() {
             new Product() {Id = 1,Name = "Iphone 14",Price = 25000 },

            new Product() {Id = 2,Name = "Iphone 15",Price = 47000 },


            new Product() {Id = 3,Name = "Iphone 16",Price = 56000 }

            }; 
        
        
        
        }
        }
    }
