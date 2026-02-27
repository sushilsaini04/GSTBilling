using GSTBilling.Models;
using Microsoft.EntityFrameworkCore;

namespace GSTBilling.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Laptop", UnitPrice = 50000m, GstRate = 18m },
            new Product { Id = 2, Name = "Printer", UnitPrice = 12000m, GstRate = 18m },
            new Product { Id = 3, Name = "Keyboard", UnitPrice = 1500m, GstRate = 12m }
        );

        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, Name = "ABC Traders", Address = "Mumbai", Gstin = "27ABCDE1234F1Z5" },
            new Customer { Id = 2, Name = "XYZ Stores", Address = "Pune", Gstin = "27XYZDE5678K1Z2" }
        );
    }
}
