using InventoryMvcApp.Data;
using InventoryMvcApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryMvcApp.Controllers;

public class BorrowersController : Controller
{
    private readonly ApplicationDbContext _context;

    public BorrowersController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Borrowers
    public async Task<IActionResult> Index(string? searchString)
    {
        var borrowers = _context.Borrowers
            .Include(b => b.BorrowRecords)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            borrowers = borrowers.Where(b =>
                b.FullName.Contains(searchString) || b.IdNumber.Contains(searchString));
        }

        ViewData["CurrentFilter"] = searchString;
        return View(await borrowers.OrderBy(b => b.FullName).ToListAsync());
    }

    // GET: Borrowers/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var borrower = await _context.Borrowers
            .Include(b => b.BorrowRecords)
            .ThenInclude(r => r.Equipment)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (borrower == null)
        {
            return NotFound();
        }

        return View(borrower);
    }

    // GET: Borrowers/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Borrowers/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,FullName,IdNumber")] Borrower borrower)
    {
        if (await _context.Borrowers.AnyAsync(b => b.IdNumber == borrower.IdNumber))
        {
            ModelState.AddModelError("IdNumber", "A borrower with this ID number already exists.");
        }

        if (ModelState.IsValid)
        {
            _context.Add(borrower);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Borrower added successfully.";
            return RedirectToAction(nameof(Index));
        }

        return View(borrower);
    }

    // GET: Borrowers/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var borrower = await _context.Borrowers.FindAsync(id);
        if (borrower == null)
        {
            return NotFound();
        }

        return View(borrower);
    }

    // POST: Borrowers/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,IdNumber")] Borrower borrower)
    {
        if (id != borrower.Id)
        {
            return NotFound();
        }

        if (await _context.Borrowers.AnyAsync(b => b.IdNumber == borrower.IdNumber && b.Id != borrower.Id))
        {
            ModelState.AddModelError("IdNumber", "A borrower with this ID number already exists.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(borrower);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Borrower updated successfully.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await BorrowerExists(borrower.Id))
                {
                    return NotFound();
                }
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(borrower);
    }

    // GET: Borrowers/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var borrower = await _context.Borrowers
            .Include(b => b.BorrowRecords)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (borrower == null)
        {
            return NotFound();
        }

        return View(borrower);
    }

    // POST: Borrowers/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var borrower = await _context.Borrowers
            .Include(b => b.BorrowRecords)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (borrower == null)
        {
            return NotFound();
        }

        // Block deletion while the borrower still has unreturned equipment
        int activeLoans = borrower.BorrowRecords.Count(r => !r.IsReturned);
        if (activeLoans > 0)
        {
            TempData["ErrorMessage"] = "Cannot delete this borrower because they still have unreturned equipment.";
            return RedirectToAction(nameof(Index));
        }

        _context.Borrowers.Remove(borrower);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Borrower deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> BorrowerExists(int id)
    {
        return await _context.Borrowers.AnyAsync(b => b.Id == id);
    }
}
