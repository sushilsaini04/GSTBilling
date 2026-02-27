using GSTBilling.Data;
using GSTBilling.Models;
using GSTBilling.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GSTBilling.Controllers;

public class InvoiceController(AppDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var invoices = await context.Invoices
            .Include(i => i.Customer)
            .Include(i => i.Items)
            .ThenInclude(ii => ii.Product)
            .OrderByDescending(i => i.InvoiceDate)
            .ToListAsync();

        return View(invoices);
    }

    public async Task<IActionResult> Create()
    {
        var vm = new CreateInvoiceViewModel
        {
            Customers = await context.Customers
                .Select(c => new SelectListItem(c.Name + " (" + c.Gstin + ")", c.Id.ToString()))
                .ToListAsync(),
            Products = await context.Products.OrderBy(p => p.Name).ToListAsync()
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateInvoiceViewModel vm)
    {
        vm.Customers = await context.Customers
            .Select(c => new SelectListItem(c.Name + " (" + c.Gstin + ")", c.Id.ToString()))
            .ToListAsync();
        vm.Products = await context.Products.OrderBy(p => p.Name).ToListAsync();

        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var productMap = await context.Products.ToDictionaryAsync(p => p.Id);
        var cleanLines = vm.Lines.Where(l => l.ProductId > 0 && l.Quantity > 0).ToList();

        if (cleanLines.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Please add at least one invoice item.");
            return View(vm);
        }

        var invoice = new Invoice
        {
            CustomerId = vm.CustomerId,
            InvoiceDate = vm.InvoiceDate,
            Items = []
        };

        foreach (var line in cleanLines)
        {
            if (!productMap.TryGetValue(line.ProductId, out var product))
            {
                continue;
            }

            invoice.Items.Add(new InvoiceItem
            {
                ProductId = product.Id,
                Quantity = line.Quantity,
                UnitPrice = product.UnitPrice,
                GstRate = product.GstRate
            });
        }

        if (invoice.Items.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "No valid products selected.");
            return View(vm);
        }

        context.Invoices.Add(invoice);
        await context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = invoice.Id });
    }

    public async Task<IActionResult> Details(int id)
    {
        var invoice = await context.Invoices
            .Include(i => i.Customer)
            .Include(i => i.Items)
            .ThenInclude(ii => ii.Product)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (invoice is null)
        {
            return NotFound();
        }

        return View(invoice);
    }
}
