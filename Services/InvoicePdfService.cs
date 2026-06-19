using QuestPDF.Fluent;
using NuptialNet.Documents;
using NuptialNet.Models;
using NuptialNet.Services;

namespace NuptialNet.Services;

public class InvoicePdfService
{
    public byte[] GeneratePdf(Invoice invoice)
    {
        var document = new InvoiceDocument(invoice);
        return document.GeneratePdf();
    }
}