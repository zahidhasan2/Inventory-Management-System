// Controllers/WarehousesController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Models;

namespace InventoryManagementSystem.Controllers
{
    public class WarehousesController : Controller
    {
        private readonly InventoryDbContext _context;

        public WarehousesController(InventoryDbContext context)
        {
            _context = context;
        }

        // GET: Warehouses
        public async Task<IActionResult> Index(string searchString)
        {
            var warehouses = _context.Warehouses.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                warehouses = warehouses.Where(w => w.Location.Contains(searchString) ||
                                                  w.Email.Contains(searchString));
            }

            ViewBag.SearchString = searchString;
            return View(await warehouses.ToListAsync());
        }

        // GET: Warehouses/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var warehouse = await _context.Warehouses
                .Include(w => w.ProductWarehouses)
                    .ThenInclude(pw => pw.Product)
                .Include(w => w.Shipments)
                .FirstOrDefaultAsync(m => m.WarehouseId == id);

            if (warehouse == null)
            {
                return NotFound();
            }

            return View(warehouse);
        }

        // GET: Warehouses/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Warehouses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("WarehouseId,Location,Capacity,Email")] Warehouse warehouse)
        {
            if (ModelState.IsValid)
            {
                // Check for duplicate email
                if (await _context.Warehouses.AnyAsync(w => w.Email == warehouse.Email))
                {
                    ModelState.AddModelError("Email", "Email already exists.");
                    return View(warehouse);
                }

                _context.Add(warehouse);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Warehouse created successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(warehouse);
        }

        // GET: Warehouses/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var warehouse = await _context.Warehouses.FindAsync(id);
            if (warehouse == null)
            {
                return NotFound();
            }
            return View(warehouse);
        }

        // POST: Warehouses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("WarehouseId,Location,Capacity,Email")] Warehouse warehouse)
        {
            if (id != warehouse.WarehouseId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Check for duplicate email (excluding current warehouse)
                    if (await _context.Warehouses.AnyAsync(w => w.Email == warehouse.Email && w.WarehouseId != id))
                    {
                        ModelState.AddModelError("Email", "Email already exists.");
                        return View(warehouse);
                    }

                    _context.Update(warehouse);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Warehouse updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!WarehouseExists(warehouse.WarehouseId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(warehouse);
        }

        // GET: Warehouses/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var warehouse = await _context.Warehouses
                .Include(w => w.ProductWarehouses)
                .Include(w => w.Shipments)
                .FirstOrDefaultAsync(m => m.WarehouseId == id);

            if (warehouse == null)
            {
                return NotFound();
            }

            return View(warehouse);
        }

        // POST: Warehouses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var warehouse = await _context.Warehouses
                .Include(w => w.ProductWarehouses)
                .Include(w => w.Shipments)
                .FirstOrDefaultAsync(w => w.WarehouseId == id);

            if (warehouse != null)
            {
                if (warehouse.Shipments.Any() || warehouse.ProductWarehouses.Any())
                {
                    TempData["Error"] = "Cannot delete warehouse. It has associated shipments or products.";
                    return RedirectToAction(nameof(Index));
                }

                _context.Warehouses.Remove(warehouse);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Warehouse deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool WarehouseExists(int id)
        {
            return _context.Warehouses.Any(e => e.WarehouseId == id);
        }
    }
}