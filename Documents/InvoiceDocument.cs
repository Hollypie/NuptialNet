using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using NuptialNet.Models;

namespace NuptialNet.Documents;

public class InvoiceDocument : IDocument
{
    private readonly Invoice _invoice;

    public InvoiceDocument(Invoice invoice)
    {
        _invoice = invoice;
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Margin(40);

            page.Header().Column(col =>
            {
                col.Item().Text($"INVOICE {_invoice.InvoiceNumber}")
                    .FontSize(20).Bold();

                col.Item().Text("Skott Briggs – Designee Officiant");
                col.Item().Text("Orem, Utah");
            });

            page.Content().Column(col =>
            {
                col.Item().PaddingTop(10).Text($"Date Issued: {_invoice.DateIssued:MM-dd-yyyy}");

                col.Item().Text($"Bill To: {_invoice.ClientCompany}");
                col.Item().Text(_invoice.ClientContactName);
                col.Item().Text($"Company ID: {_invoice.ClientCompanyId}");

                col.Item().PaddingTop(20).Text("Ceremonies").Bold();

                foreach (var ceremony in _invoice.Ceremonies)
                {
                    col.Item().PaddingTop(10).Text(
                        $"{ceremony.CoupleNames} - {ceremony.CeremonyDateTime:g}");

                    foreach (var item in ceremony.Items)
                    {
                        col.Item().Text(
                            $"{item.Description} | Qty: {item.Quantity} | Rate: ${item.Rate}");
                    }
                }

                col.Item().PaddingTop(20).Text($"TOTAL: ${_invoice.Total}")
                    .Bold().FontSize(16);

                col.Item().PaddingTop(20).Text("PayPal: paypal.me/Skottster");
            });
        });
    }
}