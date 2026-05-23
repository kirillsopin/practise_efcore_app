using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

public class Product
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required(ErrorMessage = "Имя продукта обязательно для заполнения")]
    [MaxLength(100, ErrorMessage = "Имя продукта должно содержать не более 100 символов")]
    public string? Name { get; set; }

    [Column(TypeName = "decimal")]
    [Range(0, double.MaxValue, ErrorMessage = "Цена должна быть больше 0")]
    public decimal Price { get; set; }

    // Add navigation property so WithMany(p => p.Orders) is valid
    public ICollection<Order> Orders { get; set; } = new List<Order>();

    public override string ToString()
    {
        return $"{Name} - {Price:C}";
    }
}
