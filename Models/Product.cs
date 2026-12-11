using System.ComponentModel.DataAnnotations;

namespace OlomShop.Models;

public class Product
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "اسم المنتج مطلوب.")]
    [StringLength(100)]
    [Display(Name = "اسم المنتج")]
    public required string Name { get; set; }

    [Range(0.01, 10000, ErrorMessage ="السعر غير صحيح.")]
    [Display(Name = "السعر")]
    public decimal Price { get; set; }

    [Display(Name = "الوصف")]
    public string? Description { get; set; }

    [Display(Name = "حالة التوفر")]
    public bool InStock { get; set; }

    [Display(Name = "الفئة")]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public string? OwnerId { get; set; }

}