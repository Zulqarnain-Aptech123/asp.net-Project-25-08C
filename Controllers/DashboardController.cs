using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using my_web_app.Data;
using my_web_app.Dto;

namespace my_web_app.Controllers
{
    public class DashboardController(AppDbContext context) : Controller
    {
        public IActionResult Index()
        {
            var list = context.Products.Select(x => new ProductDto
            {
                ProductId = x.ProductId,
                ProductName = x.ProductName,
                ProductDescription = x.ProductDescription,
                ProductPrice = x.ProductPrice,
                ProductVariation = x.ProductVariation
            }).ToList();
            return View(list);
        }
        public IActionResult ProductForm() => View();
        public async Task<IActionResult> CreateProduct(ProductDto dto)
        {
            if (dto == null)
            {
                ViewBag.ErrorMessage = "Kindly Fill all the details";
                return View("ProductForm");
            }
            context.Products.Add(new Models.Product
            {
                ProductName = dto.ProductName,
                ProductDescription = dto.ProductDescription,
                ProductPrice = dto.ProductPrice,
                ProductVariation = dto.ProductVariation
            });
            await context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeleteProduct(int productid)
        {
            var product = await context.Products.FirstOrDefaultAsync(x => x.ProductId == productid);
            context.Products.Remove(product);
            await context.SaveChangesAsync();
            return RedirectToAction("Index");

        }
        public async Task<IActionResult> UpdateProductForm(int id)
        {
            var data = await context.Products.FirstOrDefaultAsync(x => x.ProductId == id);

            return View(new ProductDto
            {
                ProductId = data.ProductId,
                ProductName = data.ProductName,
                ProductDescription = data.ProductDescription,
                ProductPrice = data.ProductPrice,
                ProductVariation = data.ProductVariation
            });
        }


        //public async Task<IActionResult> UpdateProduct(ProductDto dto)
        //{
        //    var product = await context.Products.FirstOrDefaultAsync(x => x.ProductId == dto.ProductId);
        //    product.ProductName = dto.ProductName;
        //    product.ProductDescription = dto.ProductDescription;
        //    product.ProductPrice = dto.ProductPrice;
        //    product.ProductVariation = dto.ProductVariation;
        //    await context.SaveChangesAsync();
        //    return RedirectToAction("Index");
        //}
        public async Task<IActionResult> UpdateProduct(ProductDto dto)
        {
            if (dto == null)
            {
                ViewBag.ErrorMessage = "Please Fill All The Detials";
                return View("UpdateProductForm");
            }

            var data = context.Products.FirstOrDefault(x => x.ProductId == dto.ProductId);

            data.ProductPrice = dto.ProductPrice;
            data.ProductName = dto.ProductName;
            data.ProductDescription = dto.ProductDescription;
            data.ProductPrice = dto.ProductPrice;
            data.ProductVariation = dto.ProductVariation;

            context.Products.Update(data);
            await context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

    }
}
