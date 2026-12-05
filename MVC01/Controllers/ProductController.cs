using Microsoft.AspNetCore.Mvc;
using MVC01.Models;

namespace MVC01.Controllers
{
    public class ProductsController : Controller

    {
        public Product GetProductById(int id)
        {

            return new Product { Id = id };
        }
    }
}
