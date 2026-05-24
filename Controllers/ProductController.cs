using ITIProject.Models;
using Microsoft.AspNetCore.Mvc;

namespace ITIProject.Controllers
{
      public class ProductController : Controller
      {
            public IActionResult GetProducts()
            {
                  ProductSimpleData data = new ProductSimpleData();
                  var products = data.GetProducts();
                  return View("ViewProducts", products);
            }
            public IActionResult GetProduct(int id)
            {
                  ProductSimpleData data = new ProductSimpleData();
                  var product = data.GetProductById(id);
                  return View("ViewProduct", product);
            }
      }
}