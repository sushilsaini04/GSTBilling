using System.ComponentModel.DataAnnotations;
using GSTBilling.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GSTBilling.ViewModels;

public class CreateInvoiceViewModel
{
    [Required]
    public int CustomerId { get; set; }

    [Required]
    public DateTime InvoiceDate { get; set; } = DateTime.Today;

    public List<CreateInvoiceLineViewModel> Lines { get; set; } =
    [
        new(),
        new()
    ];

    public List<SelectListItem> Customers { get; set; } = [];
    public List<Product> Products { get; set; } = [];
}

public class CreateInvoiceLineViewModel
{
    [Required]
    public int ProductId { get; set; }

    [Range(1, 100000)]
    public int Quantity { get; set; } = 1;
}
