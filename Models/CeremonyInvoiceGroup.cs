namespace NuptialNet.Models;

public class CeremonyInvoiceGroup
{
    public string CoupleNames { get; set; } = "";

    public DateTime CeremonyDateTime { get; set; }

    public List<InvoiceItem> Items { get; set; } = new();
}