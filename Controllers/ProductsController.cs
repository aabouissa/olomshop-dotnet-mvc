using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OlomShop.Data;
using OlomShop.Models;

namespace OlomShop.Controllers
{
    public class ProductsController : Controller
    {
        private readonly AppDbContext _db;

        //Injection of Database
        public ProductsController(AppDbContext db) => _db = db;

        // GET: ProductsController
        public async Task<ActionResult> Index()
        {
            var products = await _db.Products.AsNoTracking().ToListAsync();
            
            return View(products);
        }

        // Empty Form
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }
            _db.Products.Add(product);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Get: Products/Details/id
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();

            return View(product);
        }

        // Update item
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product is null) return NotFound();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Product product, int id)
        {
            if (id != product.Id) return BadRequest();
            if (!ModelState.IsValid) return View(product);

            _db.Products.Update(product);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Get: prodicts/Delete/id
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();

            return View(product);
        }

        // Post: Products/Delete/id
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product != null)
            {
                _db.Products.Remove(product);
                await _db.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

    }
}
