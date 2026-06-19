using Microsoft.AspNetCore.Mvc;
using NuptialNet.Models;
using NuptialNet.Services;

namespace NuptialNet.Endpoints;

public static class InvoiceEndpoints
{
    public static void MapInvoiceEndpoints(this WebApplication app)
    {
        app.MapPost("/api/invoice/download",
            ([FromBody] Invoice invoice,
             InvoicePdfService pdfService) =>
            {
                var pdfBytes = pdfService.GeneratePdf(invoice);

                var fileName = $"Invoice_{invoice.InvoiceNumber}.pdf";

                return Results.File(
                    pdfBytes,
                    "application/pdf",
                    fileName);
            });
    }
}