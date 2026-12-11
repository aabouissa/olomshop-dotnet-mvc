using System;
using System.ComponentModel.DataAnnotations;

namespace OlomShop.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "اسم الفئة مطلوب")]
    [StringLength(60)]
    public string Name { get; set; } = string.Empty;

    public List<Product> Products { get; set; } = new();

}
