using InventoryMvcApp.Data;
using InventoryMvcApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InventoryMvcApp.Controllers;

/// <summary>
/// Handles borrowing and returning of equipment.
/// Business rules:
///  1) Borrowing is blocked when the equipment is under repair (!IsOperational)
///     or when AvailableStock is less than the requested quantity.
///  2) Borrowing deducts the quantity from AvailableStock automatically.
///  3) Returning (or deleting an unreturned record) restores the stock.
/// </summary>
public class BorrowRecordsController : Controller
{
    private readonly ApplicationDbContext _context;

    public BorrowRecordsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: BorrowRecords  (search by borrower/equipment, filter by status)
    public async Task<IActionResult> Index(string? searchString, string? status)
    {
        var records = _context.BorrowRecords
            .Include(r => r.Borrower)
            .Include(r => r.Equipment)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            records = records.Where(r =>
                r.Borrower!.FullName.Contains(searchString) ||
                r.Borrower!.IdNumber.Contains(searchString) ||
                r.Equipment!.ItemName.Contains(searchString) ||
                r.Equipment!.AssetTag.Contains(searchString));
        }

        status = string.IsNullOrWhiteSpace(status) ? "all" : status.ToLowerInvariant();
        if (status == "active")
        {
            records = records.Where(r => !r.IsReturned);
        }
        else if (status == "returned")
        {
            records = records.Where(r => r.IsReturned);
        }

        ViewData["CurrentFilter"] = searchString;
        ViewData["CurrentStatus"] = status;

        return View(await records.OrderByDescending(r => r.BorrowDate).ThenByDescending(r => r.Id).ToListAsync());
    }

    // GET: BorrowRecords/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var record = await _context.BorrowRecords
            .Include(r => r.Borrower)
            .Include(r => r.Equipment)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (record == null)
        {
            return NotFound();
        }

        return View(record);
    }

    // GET: BorrowRecords/Create  (Borrow Item form)
    public async Task<IActionResult> Create()
    {
        await PopulateDropDownsAsync();
        return View(new BorrowRecord { BorrowDate = DateTime.Today });
    }

    // POST: BorrowRecords/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,BorrowerId,EquipmentId,Quantity,BorrowDate,IsReturned")] BorrowRecord record)
    {
        var equipment = await _context.Equipments.FindAsync(record.EquipmentId);

        // ----- Stock validation rules -----
        if (equipment == null)
        {
            ModelState.AddModelError("EquipmentId", "Please select a valid equipment item.");
        }
        else
        {
            if (!equipment.IsOperational)
            {
                ModelState.AddModelError("", $"\"{equipment.ItemName}\" is under repair and cannot be borrowed.");
            }

            if (record.Quantity < 1)
            {
                ModelState.AddModelError("Quantity", "Quantity must be at least 1.");
            }
            else if (equipment.AvailableStock < record.Quantity)
            {
                ModelState.AddModelError("Quantity",
                    $"Insufficient stock. Only {equipment.AvailableStock} unit(s) of \"{equipment.ItemName}\" are available.");
            }
        }

        if (ModelState.IsValid && equipment != null)
        {
            // Automatic stock deduction
            equipment.AvailableStock -= record.Quantity;
            record.IsReturned = false;

            _context.Add(record);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Equipment borrowed successfully. Stock has been updated.";
            return RedirectToAction(nameof(Index));
        }

        await PopulateDropDownsAsync(record.BorrowerId, record.EquipmentId);
        return View(record);
    }

    // GET: BorrowRecords/Return/5  (confirmation page)
    public async Task<IActionResult> Return(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var record = await _context.BorrowRecords
            .Include(r => r.Borrower)
            .Include(r => r.Equipment)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (record == null)
        {
            return NotFound();
        }

        return View(record);
    }

    // POST: BorrowRecords/Return/5  (Return Item action — restores stock)
    [HttpPost, ActionName("Return")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReturnConfirmed(int id)
    {
        var record = await _context.BorrowRecords
            .Include(r => r.Equipment)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (record == null)
        {
            return NotFound();
        }

        if (!record.IsReturned && record.Equipment != null)
        {
            // Automatic stock restoration
            record.IsReturned = true;
            record.Equipment.AvailableStock = Math.Min(
                record.Equipment.TotalQuantity,
                record.Equipment.AvailableStock + record.Quantity);

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Item returned successfully. Stock has been restored.";
        }
        else
        {
            TempData["ErrorMessage"] = "This borrow record has already been returned.";
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: BorrowRecords/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var record = await _context.BorrowRecords
            .Include(r => r.Borrower)
            .Include(r => r.Equipment)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (record == null)
        {
            return NotFound();
        }

        return View(record);
    }

    // POST: BorrowRecords/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var record = await _context.BorrowRecords
            .Include(r => r.Equipment)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (record == null)
        {
            return NotFound();
        }

        // Deleting an unreturned record restores its stock first
        if (!record.IsReturned && record.Equipment != null)
        {
            record.Equipment.AvailableStock = Math.Min(
                record.Equipment.TotalQuantity,
                record.Equipment.AvailableStock + record.Quantity);
        }

        _context.BorrowRecords.Remove(record);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Borrow record deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    // ----- Shared helpers -----

    private async Task PopulateDropDownsAsync(object? selectedBorrower = null, object? selectedEquipment = null)
    {
        ViewData["BorrowerId"] = new SelectList(
            await _context.Borrowers.OrderBy(b => b.FullName).ToListAsync(),
            "Id", "FullName", selectedBorrower);

        var equipmentList = (await _context.Equipments
                .OrderBy(e => e.ItemName)
                .Select(e => new { e.Id, e.AssetTag, e.ItemName, e.AvailableStock })
                .ToListAsync())
            .Select(e => new
            {
                e.Id,
                Label = $"{e.AssetTag} - {e.ItemName} (Available: {e.AvailableStock})"
            })
            .ToList();

        ViewData["EquipmentId"] = new SelectList(equipmentList, "Id", "Label", selectedEquipment);
    }
}
