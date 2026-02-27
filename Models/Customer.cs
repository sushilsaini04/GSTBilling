using System.ComponentModel.DataAnnotations;

namespace GSTBilling.Models;

public class Customer
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Address { get; set; } = string.Empty;

    [Required, StringLength(15)]
    public string Gstin { get; set; } = string.Empty;
}
