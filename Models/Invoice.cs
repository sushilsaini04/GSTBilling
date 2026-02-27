using System.ComponentModel.DataAnnotations;

namespace GSTBilling.Models;

public class Invoice
{
    public int Id { get; set; }

    [Required]
    public DateTime InvoiceDate { get; set; } = DateTime.Today;

    [Required]
    public int CustomerId { get; set; }

    public Customer? Customer { get; set; }

    public List<InvoiceItem> Items { get; set; } = [];

    public decimal SubTotal => Items.Sum(i => i.LineAmount);
    public decimal GstAmount => Items.Sum(i => i.GstAmount);
    public decimal GrandTotal => SubTotal + GstAmount;
}
