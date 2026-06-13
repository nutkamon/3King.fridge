using System.ComponentModel.DataAnnotations;

namespace _3King.fridge.Models;

public class SaleOrder
{
    public int Id { get; set; }

    [StringLength(30)]
    public string OrderNumber { get; set; } = ""; // e.g. "3K-20260612-001"

    [Required]
    public DateTime Date { get; set; } = DateTime.Today;

    public decimal ItemsTotal  { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal GrandTotal  { get; set; } // ItemsTotal + DeliveryFee

    [StringLength(500)]
    public string? Note { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public List<SaleOrderItem> Items { get; set; } = new();
}
