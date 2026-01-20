// Controllers/ShipmentsController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Models;

namespace InventoryManagementSystem.Controllers
{
    public class ShipmentsController : Controller
    {
        private readonly InventoryDbContext _context;

        public ShipmentsController(InventoryDbContext context)
        {
            _context = context;
        }

        // GET: Shipments
        public async Task<IActionResult> Index(string status, int? warehouseId)
        {
            var shipments = _context.Shipments
                .Include(s => s.Order)
                    .ThenInclude(o => o.Customer)
                .Include(s => s.Warehouse)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                shipments = shipments.Where(s => s.Status == status);
            }

            if (warehouseId.HasValue && warehouseId.Value > 0)
            {
                shipments = shipments.Where(s => s.WarehouseId == warehouseId.Value);
            }

            ViewBag.Warehouses = new SelectList(await _context.Warehouses.ToListAsync(), "WarehouseId", "Location");
            ViewBag.Statuses = new List<string> { "Pending", "In Transit", "Delivered", "Cancelled" };
            ViewBag.SelectedStatus = status;
            ViewBag.SelectedWarehouse = warehouseId;

            return View(await shipments.OrderByDescending(s => s.ShipmentDate).ToListAsync());
        }

        // GET: Shipments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var shipment = await _context.Shipments
                .Include(s => s.Order)
                    .ThenInclude(o => o.Customer)
                .Include(s => s.Warehouse)
                .FirstOrDefaultAsync(m => m.ShipmentId == id);

            if (shipment == null)
            {
                return NotFound();
            }

            return View(shipment);
        }

        // GET: Shipments/Create
        public IActionResult Create()
        {
            ViewData["OrderId"] = new SelectList(_context.Orders.Include(o => o.Customer)
                .Select(o => new { o.OrderId, DisplayText = $"Order #{o.OrderId} - {o.Customer.Name}" }),
                "OrderId", "DisplayText");
            ViewData["WarehouseId"] = new SelectList(_context.Warehouses, "WarehouseId", "Location");
            ViewBag.Statuses = new List<string> { "Pending", "In Transit", "Delivered", "Cancelled" };

            var model = new Shipment { ShipmentDate = DateTime.Today, Status = "Pending" };
            return View(model);
        }

        // POST: Shipments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Shipment shipment)
        {
            // Remove auto-generated fields from validation
            ModelState.Remove("ShipmentId");
            ModelState.Remove("Order");
            ModelState.Remove("Warehouse");

            if (ModelState.IsValid)
            {
                // Set default date if not provided
                if (shipment.ShipmentDate == default)
                {
                    shipment.ShipmentDate = DateTime.Today;
                }

                // Set default status if empty
                if (string.IsNullOrEmpty(shipment.Status))
                {
                    shipment.Status = "Pending";
                }

                _context.Add(shipment);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Shipment created successfully!";
                return RedirectToAction(nameof(Index));
            }

            // Log validation errors for debugging
            var errors = ModelState.Values.SelectMany(v => v.Errors);
            foreach (var error in errors)
            {
                System.Diagnostics.Debug.WriteLine(error.ErrorMessage);
            }

            ViewData["OrderId"] = new SelectList(_context.Orders.Include(o => o.Customer)
                .Select(o => new { o.OrderId, DisplayText = $"Order #{o.OrderId} - {o.Customer.Name}" }),
                "OrderId", "DisplayText", shipment.OrderId);
            ViewData["WarehouseId"] = new SelectList(_context.Warehouses, "WarehouseId", "Location", shipment.WarehouseId);
            ViewBag.Statuses = new List<string> { "Pending", "In Transit", "Delivered", "Cancelled" };
            return View(shipment);
        }

        // GET: Shipments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var shipment = await _context.Shipments.FindAsync(id);
            if (shipment == null)
            {
                return NotFound();
            }

            ViewData["OrderId"] = new SelectList(_context.Orders.Include(o => o.Customer)
                .Select(o => new { o.OrderId, DisplayText = $"Order #{o.OrderId} - {o.Customer.Name}" }),
                "OrderId", "DisplayText", shipment.OrderId);
            ViewData["WarehouseId"] = new SelectList(_context.Warehouses, "WarehouseId", "Location", shipment.WarehouseId);
            ViewBag.Statuses = new List<string> { "Pending", "In Transit", "Delivered", "Cancelled" };
            return View(shipment);
        }

        // POST: Shipments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ShipmentId,OrderId,WarehouseId,ShipmentDate,Status")] Shipment shipment)
        {
            if (id != shipment.ShipmentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(shipment);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Shipment updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ShipmentExists(shipment.ShipmentId))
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

            ViewData["OrderId"] = new SelectList(_context.Orders.Include(o => o.Customer)
                .Select(o => new { o.OrderId, DisplayText = $"Order #{o.OrderId} - {o.Customer.Name}" }),
                "OrderId", "DisplayText", shipment.OrderId);
            ViewData["WarehouseId"] = new SelectList(_context.Warehouses, "WarehouseId", "Location", shipment.WarehouseId);
            ViewBag.Statuses = new List<string> { "Pending", "In Transit", "Delivered", "Cancelled" };
            return View(shipment);
        }

        // GET: Shipments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var shipment = await _context.Shipments
                .Include(s => s.Order)
                    .ThenInclude(o => o.Customer)
                .Include(s => s.Warehouse)
                .FirstOrDefaultAsync(m => m.ShipmentId == id);

            if (shipment == null)
            {
                return NotFound();
            }

            return View(shipment);
        }

        // POST: Shipments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var shipment = await _context.Shipments.FindAsync(id);
            if (shipment != null)
            {
                _context.Shipments.Remove(shipment);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Shipment deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ShipmentExists(int id)
        {
            return _context.Shipments.Any(e => e.ShipmentId == id);
        }
    }
}