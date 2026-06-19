namespace NuptialNet.Models;

public class Invoice
{
    public int Id { get; set; }

    public string InvoiceNumber { get; set; } = "";

    public DateTime DateIssued { get; set; } = DateTime.Today;

    public string ClientCompany { get; set; } = "";

    public string ClientContactName { get; set; } = "";

    public string ClientCompanyId { get; set; } = "";

    public List<CeremonyInvoiceGroup> Ceremonies { get; set; } = new();

    public decimal Total => Ceremonies
        .SelectMany(c => c.Items)
        .Sum(i => i.Quantity * i.Rate);
}