using System.ComponentModel.DataAnnotations;

namespace NuptialNet.Models;

public class InvoiceItem
{
    [Required]
    public string Description { get; set; } = "";

    [Range(1, 100)]
    public int Quantity { get; set; } = 1;

    [Range(0.01, 10000)]
    public decimal Rate { get; set; }
}