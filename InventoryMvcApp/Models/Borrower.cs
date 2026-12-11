using System.ComponentModel.DataAnnotations;

namespace InventoryMvcApp.Models;

/// <summary>
/// A person (student / faculty) allowed to borrow laboratory equipment.
/// </summary>
public class Borrower
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "ID number is required.")]
    [StringLength(30, ErrorMessage = "ID number cannot exceed 30 characters.")]
    [Display(Name = "ID Number")]
    public string IdNumber { get; set; } = string.Empty;

    // One-to-many navigation property (a borrower has many borrow records)
    public List<BorrowRecord> BorrowRecords { get; set; } = new();
}
