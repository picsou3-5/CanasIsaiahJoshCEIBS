using System.ComponentModel.DataAnnotations;

namespace InventoryMvcApp.Models;

/// <summary>
/// Transaction record: who borrowed which equipment, how many units and when.
/// </summary>
public class BorrowRecord
{
    public int Id { get; set; }

    [Display(Name = "Borrower")]
    public int BorrowerId { get; set; }

    [Display(Name = "Equipment")]
    public int EquipmentId { get; set; }

    [Range(1, 500, ErrorMessage = "Quantity must be at least 1.")]
    public int Quantity { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Borrow Date")]
    public DateTime BorrowDate { get; set; }

    [Display(Name = "Returned")]
    public bool IsReturned { get; set; }

    // ----- Relational navigation properties -----

    public Borrower? Borrower { get; set; }

    public Equipment? Equipment { get; set; }
}
