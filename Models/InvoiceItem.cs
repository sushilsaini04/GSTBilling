using System.ComponentModel.DataAnnotations;

namespace GSTBilling.Models;

public class InvoiceItem
{
    public int Id { get; set; }

    [Required]
    public int InvoiceId { get; set; }

    public Invoice? Invoice { get; set; }

    [Required]
    public int ProductId { get; set; }

    public Product? Product { get; set; }

    [Range(1, 100000)]
    public int Quantity { get; set; }

    [Range(0, 1000000)]
    public decimal UnitPrice { get; set; }

    [Range(0, 100)]
    public decimal GstRate { get; set; }

    public decimal LineAmount => Quantity * UnitPrice;
    public decimal GstAmount => Math.Round(LineAmount * GstRate / 100m, 2);
}
