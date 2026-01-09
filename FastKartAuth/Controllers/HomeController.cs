using System.Diagnostics;
using System.Security.Claims;
using System.Threading.Tasks;
using FastKartAuth.Contexts;
using FastKartAuth.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FastKartAuth.Controllers
{
    public class HomeController(AppDbContext _context) : Controller
    {
      

        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.ToListAsync();
            return View(products);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public async Task<IActionResult> AddToBasket (int productId)
        {
            var isExistProduct = await _context.Products.AnyAsync(x=>x.Id==productId);
            if (isExistProduct == false)
            {
                return NotFound();
            }
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
            var isExistUser =await _context.Users.AnyAsync(x => x.Id == userId);

            if (!isExistUser)
            {
                return BadRequest();
            }
            var existBasketItem = await _context.BasketItems.FirstOrDefaultAsync(x => x.AppUserId == userId && x.ProductId == productId);
            if (existBasketItem is { })
            {
                existBasketItem.Count++;
                _context.BasketItems.Update(existBasketItem);
                await _context.SaveChangesAsync();
            }
            else
            {
                BasketItem basketItem = new()
                {
                    ProductId = productId,
                    AppUserId = userId,
                    Count = 1
                };
                await _context.BasketItems.AddAsync(basketItem);
              
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
