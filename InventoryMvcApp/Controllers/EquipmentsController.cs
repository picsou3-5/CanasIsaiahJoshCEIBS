using InventoryMvcApp.Data;
using InventoryMvcApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InventoryMvcApp.Controllers;

public class EquipmentsController : Controller
{
    private readonly ApplicationDbContext _context;

    public EquipmentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Equipments  (server-side Search/Filter by ItemName / AssetTag and Category)
    public async Task<IActionResult> Index(string? searchString, int? categoryId)
    {
        var equipments = _context.Equipments
            .Include(e => e.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            equipments = equipments.Where(e =>
                e.ItemName.Contains(searchString) || e.AssetTag.Contains(searchString));
        }

        if (categoryId.HasValue)
        {
            equipments = equipments.Where(e => e.CategoryId == categoryId.Value);
        }

        ViewData["SearchString"] = searchString;
        ViewData["CategoryId"] = categoryId;
        ViewData["CategoryList"] = new SelectList(
            await _context.Categories.OrderBy(c => c.Name).ToListAsync(),
            "Id", "Name", categoryId);

        return View(await equipments.OrderBy(e => e.ItemName).ToListAsync());
    }

    // GET: Equipments/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var equipment = await _context.Equipments
            .Include(e => e.Category)
            .Include(e => e.BorrowRecords)
            .ThenInclude(r => r.Borrower)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (equipment == null)
        {
            return NotFound();
        }

        return View(equipment);
    }

    // GET: Equipments/Create
    public async Task<IActionResult> Create()
    {
        await PopulateCategoryDropDownAsync();
        return View(new Equipment { DateAcquired = DateTime.Today, IsOperational = true });
    }

    // POST: Equipments/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,AssetTag,ItemName,Brand,CategoryId,UnitCost,TotalQuantity,AvailableStock,DateAcquired,IsOperational")] Equipment equipment)
    {
        await ValidateEquipmentAsync(equipment);

        if (ModelState.IsValid)
        {
            _context.Add(equipment);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Equipment created successfully.";
            return RedirectToAction(nameof(Index));
        }

        await PopulateCategoryDropDownAsync(equipment.CategoryId);
        return View(equipment);
    }

    // GET: Equipments/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var equipment = await _context.Equipments.FindAsync(id);
        if (equipment == null)
        {
            return NotFound();
        }

        await PopulateCategoryDropDownAsync(equipment.CategoryId);
        return View(equipment);
    }

    // POST: Equipments/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,AssetTag,ItemName,Brand,CategoryId,UnitCost,TotalQuantity,AvailableStock,DateAcquired,IsOperational")] Equipment equipment)
    {
        if (id != equipment.Id)
        {
            return NotFound();
        }

        await ValidateEquipmentAsync(equipment);

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(equipment);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Equipment updated successfully.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await EquipmentExists(equipment.Id))
                {
                    return NotFound();
                }
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        await PopulateCategoryDropDownAsync(equipment.CategoryId);
        return View(equipment);
    }

    // GET: Equipments/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var equipment = await _context.Equipments
            .Include(e => e.Category)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (equipment == null)
        {
            return NotFound();
        }

        return View(equipment);
    }

    // POST: Equipments/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var equipment = await _context.Equipments
            .Include(e => e.BorrowRecords)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (equipment == null)
        {
            return NotFound();
        }

        // Block deletion while units are still out on loan
        int activeLoans = equipment.BorrowRecords.Count(r => !r.IsReturned);
        if (activeLoans > 0)
        {
            TempData["ErrorMessage"] = "Cannot delete this equipment because it still has active borrow records.";
            return RedirectToAction(nameof(Index));
        }

        _context.Equipments.Remove(equipment);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Equipment deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    // ----- Shared helpers -----

    private async Task PopulateCategoryDropDownAsync(object? selected = null)
    {
        ViewData["CategoryId"] = new SelectList(
            await _context.Categories.OrderBy(c => c.Name).ToListAsync(),
            "Id", "Name", selected);
    }

    private async Task ValidateEquipmentAsync(Equipment equipment)
    {
        // Unique asset tag
        if (await _context.Equipments.AnyAsync(e => e.AssetTag == equipment.AssetTag && e.Id != equipment.Id))
        {
            ModelState.AddModelError("AssetTag", "This asset tag is already used by another equipment.");
        }

        // Available stock can never exceed total quantity
        if (equipment.AvailableStock > equipment.TotalQuantity)
        {
            ModelState.AddModelError("AvailableStock", "Available stock cannot be greater than total quantity.");
        }
    }

    private async Task<bool> EquipmentExists(int id)
    {
        return await _context.Equipments.AnyAsync(e => e.Id == id);
    }
}
