using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace sixteen_clothing.Models;

public class Product
{
    public int Id { get; set; }

    public string? ImagePath { get; set; }

    [Required]
    [MaxLength(30, ErrorMessage = "Ad 30 dan çox ola bilməz")]
    public string Title { get; set; }

    public int Price { get; set; }

    public string? Description { get; set; }

    [NotMapped]
    public IFormFile? Photo { get; set; }
}
