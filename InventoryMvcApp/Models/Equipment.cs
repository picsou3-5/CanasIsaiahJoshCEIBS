using System.ComponentModel.DataAnnotations;

namespace InventoryMvcApp.Models;

/// <summary>
/// Primary entity: laboratory equipment with the 10 required columns.
/// </summary>
public class Equipment
{
    // 1. Unique equipment identifier (auto-incrementing Primary Key)
    public int Id { get; set; }

    // 2. Unique lab asset code (e.g., LAB-PC-001)
    [Required(ErrorMessage = "Asset tag is required.")]
    [StringLength(20, ErrorMessage = "Asset tag cannot exceed 20 characters.")]
    [Display(Name = "Asset Tag")]
    public string AssetTag { get; set; } = string.Empty;

    // 3. Equipment name (e.g., Canon DSLR, Oscilloscope)
    [Required(ErrorMessage = "Item name is required.")]
    [StringLength(100, ErrorMessage = "Item name cannot exceed 100 characters.")]
    [Display(Name = "Item Name")]
    public string ItemName { get; set; } = string.Empty;

    // 4. Manufacturer or brand (e.g., Dell, Sony, Epson)
    [Required(ErrorMessage = "Brand is required.")]
    [StringLength(60, ErrorMessage = "Brand cannot exceed 60 characters.")]
    public string Brand { get; set; } = string.Empty;

    // 5. Foreign Key linking to Category (One-to-Many)
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    // 6. Acquisition cost per unit in PHP
    [Range(0, 500000, ErrorMessage = "Unit cost must be between 0 and 500,000.")]
    [Display(Name = "Unit Cost (PHP)")]
    public decimal UnitCost { get; set; }

    // 7. Total physical units owned by the laboratory
    [Range(1, 500, ErrorMessage = "Total quantity must be between 1 and 500.")]
    [Display(Name = "Total Quantity")]
    public int TotalQuantity { get; set; }

    // 8. Current units available for borrowing (auto-deducted / restored)
    [Range(0, 500, ErrorMessage = "Available stock must be between 0 and 500.")]
    [Display(Name = "Available Stock")]
    public int AvailableStock { get; set; }

    // 9. Date the equipment was purchased/added
    [DataType(DataType.Date)]
    [Display(Name = "Date Acquired")]
    public DateTime DateAcquired { get; set; }

    // 10. Condition flag (True = Operational/Available, False = Under Repair)
    [Display(Name = "Operational")]
    public bool IsOperational { get; set; }

    // ----- Relational navigation properties -----

    public Category? Category { get; set; }

    public List<BorrowRecord> BorrowRecords { get; set; } = new();
}
