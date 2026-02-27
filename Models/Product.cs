using System.ComponentModel.DataAnnotations;

namespace GSTBilling.Models;

public class Product
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(0, 1000000)]
    public decimal UnitPrice { get; set; }

    [Range(0, 100)]
    public decimal GstRate { get; set; } = 18;
}
