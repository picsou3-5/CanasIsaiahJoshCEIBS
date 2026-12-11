using System.ComponentModel.DataAnnotations;

namespace InventoryMvcApp.Models;

/// <summary>
/// Equipment category (parent of the one-to-many Category → Equipment relationship).
/// </summary>
public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Category name is required.")]
    [StringLength(80)]
    [Display(Name = "Category Name")]
    public string Name { get; set; } = string.Empty;

    // One-to-many navigation property (a category has many equipments)
    public List<Equipment> Equipments { get; set; } = new();
}
