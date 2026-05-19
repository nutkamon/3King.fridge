using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _3King.fridge.Models;

public class FridgeListing
{
    public int     Id           { get; set; }

    [Required, MaxLength(200)]
    public string  Name         { get; set; } = "";

    [MaxLength(100)]
    public string  Brand        { get; set; } = "";

    [MaxLength(100)]
    public string  Type         { get; set; } = "";         // ประเภทตู้แช่

    [MaxLength(50)]
    public string  Condition    { get; set; } = "";         // ใหม่/ดีมาก/ดี/พอใช้

    [MaxLength(1000)]
    public string  Description  { get; set; } = "";

    [MaxLength(500)]
    public string  ImageUrl     { get; set; } = "";         // path ใน wwwroot

    // ── ขนาด ──
    public int?    WidthCm      { get; set; }
    public int?    HeightCm     { get; set; }
    public int?    DepthCm      { get; set; }
    public decimal? CapacityL   { get; set; }               // ลิตร

    // ── ราคา / ประมูล ──
    [Column(TypeName = "decimal(18,2)")]
    public decimal StartPrice   { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal CurrentPrice { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? BuyNowPrice { get; set; }

    public int     MinIncrement { get; set; } = 200;        // บิดขั้นต่ำ (บาท)

    public int     BidCount     { get; set; } = 0;

    // ── เวลา ──
    public DateTime StartAt     { get; set; }
    public DateTime EndAt       { get; set; }

    // ── สถานะ: active | ending | soon | ended ──
    [MaxLength(20)]
    public string  Status       { get; set; } = "active";

    public DateTime CreatedAt   { get; set; } = DateTime.Now;

    // ── Navigation ──
    public List<BidRecord> Bids { get; set; } = new();
}

public class BidRecord
{
    public int      Id          { get; set; }
    public int      ListingId   { get; set; }

    [MaxLength(100)]
    public string   BidderName  { get; set; } = "";

    public string?  UserId      { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal  Amount      { get; set; }

    public DateTime PlacedAt    { get; set; } = DateTime.Now;
    public bool     IsWinning   { get; set; } = false;

    public FridgeListing? Listing { get; set; }
}
