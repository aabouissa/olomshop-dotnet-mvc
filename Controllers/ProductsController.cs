using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OlomShop.Data;
using OlomShop.Models;
using System.Security.Claims;

namespace OlomShop.Controllers
{
    [Authorize]                     // You should login
    public class ProductsController : Controller
    {
        private readonly AppDbContext _db;

        private bool CanManage(Product p) => User.IsInRole("Admin") || (p.OwnerId != null && p.OwnerId == User.FindFirstValue(ClaimTypes.NameIdentifier));

        //Injection of Database
        public ProductsController(AppDbContext db) => _db = db;

        // GET: ProductsController
        [AllowAnonymous]
        public async Task<ActionResult> Index()
        {
            var products = await _db.Products.AsNoTracking().ToListAsync();
            
            return View(products);
        }

        // Empty Form
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(_db.Categories, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Name, Price, Description, CategoryId")] Product product)
        {
            ModelState.Remove(nameof(Product.Category));

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(_db.Categories, "id", "Name", product.CategoryId);
                return View(product);
            }

            product.OwnerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            _db.Products.Add(product);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Get: Products/Details/id
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var product = await _db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();

            return View(product);
        }

        // Update item
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();
            if (!CanManage(product)) return Forbid();   // صفحة Access Denied

            ViewBag.Categories = new SelectList(_db.Categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, 
        [Bind("Id,Name,Price,Description,CategoryId,InStock")] Product product)
        {
            if (id != product.Id) return BadRequest();
            var existing = await _db.Products.FindAsync(id);
            if (existing == null) return NotFound();
            if(!CanManage(existing)) return Forbid();
            ModelState.Remove(nameof(product.Category));

            if (!ModelState.IsValid) 
            {
                ViewBag.Categories = new SelectList(_db.Categories, "Id", "Name", product.CategoryId);
                return View(product);
            }

            existing.Name = product.Name;
            existing.Price = product.Price;
            existing.Description = product.Description;
            existing.CategoryId = product.CategoryId;
            existing.InStock = product.InStock;

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Get: prodicts/Delete/id
        [Authorize(Roles = "Admin")]            // Only admin can delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();

            return View(product);
        }

        // Post: Products/Delete/id
        [Authorize(Roles = "Admin")]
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
