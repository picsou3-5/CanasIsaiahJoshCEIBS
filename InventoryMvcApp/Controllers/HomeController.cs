using System.Diagnostics;
using InventoryMvcApp.Data;
using InventoryMvcApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryMvcApp.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Dashboard with LINQ aggregate statistics
    public async Task<IActionResult> Index()
    {
        ViewData["TotalEquipmentItems"] = await _context.Equipments.CountAsync();
        ViewData["TotalUnits"] = await _context.Equipments.SumAsync(e => (int?)e.TotalQuantity) ?? 0;
        ViewData["AvailableUnits"] = await _context.Equipments.SumAsync(e => (int?)e.AvailableStock) ?? 0;
        ViewData["ActiveBorrows"] = await _context.BorrowRecords.CountAsync(r => !r.IsReturned);
        ViewData["TotalBorrowers"] = await _context.Borrowers.CountAsync();
        ViewData["UnderRepair"] = await _context.Equipments.CountAsync(e => !e.IsOperational);

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
