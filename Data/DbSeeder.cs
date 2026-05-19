using _3King.fridge.Data;
using _3King.fridge.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace _3King.fridge.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, IServiceProvider services)
    {
        // migrate ให้ทันสมัยก่อนเสมอ
        await db.Database.MigrateAsync();

        // ── Seed Fridge Listings (ครั้งเดียว) ─────────────────
        if (!await db.FridgeListings.AnyAsync())
        {

        var now = DateTime.Now;

        var listings = new List<FridgeListing>
        {
            // 1 ─ ตู้แช่ลายพริกแกง (ฝาสไลด์กระจก ขนาดใหญ่)
            new()
            {
                Name         = "ตู้แช่ฝาสไลด์กระจก ลายพริกแกง ขนาดใหญ่",
                Brand        = "ไม่ระบุยี่ห้อ",
                Type         = "ตู้แช่แข็งฝาสไลด์",
                Condition    = "ดี",
                Description  = "ตู้แช่ฝาสไลด์กระจกขนาดใหญ่ สติ๊กเกอร์ลายพริกแกงต้นตำรับไทยแท้ มีถาดสแตนเลส 8 ช่อง สภาพพร้อมใช้งาน ระบบความเย็นทำงานปกติ",
                ImageUrl     = "/images/fridges/fridge_01.jpg",
                WidthCm      = 150, HeightCm = 90, DepthCm = 75,
                CapacityL    = 400,
                StartPrice   = 8000,
                CurrentPrice = 9200,
                BuyNowPrice  = 18000,
                MinIncrement = 200,
                BidCount     = 6,
                StartAt      = now.AddDays(-2),
                EndAt        = now.AddHours(18),
                Status       = "active",
                CreatedAt    = now.AddDays(-2),
            },

            // 2 ─ ตู้แช่ลาย ไอยรา FRUITY สีเขียว (ขนาดกลาง)
            new()
            {
                Name         = "ตู้แช่ฝาสไลด์กระจก ลาย Fruity Ice Cream สีเขียว",
                Brand        = "ไอยรา",
                Type         = "ตู้แช่ไอศกรีม",
                Condition    = "ดีมาก",
                Description  = "ตู้แช่ฝาสไลด์กระจก 2 บาน ลายผลไม้หลากสี ไอยรา FRUITY ICE CREAM POP สีเขียวสดใส สภาพดีมาก พร้อมตะกร้าเหล็กด้านใน",
                ImageUrl     = "/images/fridges/fridge_02.jpg",
                WidthCm      = 120, HeightCm = 85, DepthCm = 65,
                CapacityL    = 280,
                StartPrice   = 6500,
                CurrentPrice = 7800,
                BuyNowPrice  = 14000,
                MinIncrement = 200,
                BidCount     = 8,
                StartAt      = now.AddDays(-1),
                EndAt        = now.AddHours(5),
                Status       = "ending",
                CreatedAt    = now.AddDays(-1),
            },

            // 3 ─ ตู้แช่ AS COOL สีขาว
            new()
            {
                Name         = "ตู้แช่ฝาสไลด์กระจก AS COOL ขนาดใหญ่พิเศษ",
                Brand        = "AS COOL",
                Type         = "ตู้แช่แข็งฝาสไลด์",
                Condition    = "ดีมาก",
                Description  = "ตู้แช่มือสอง AS COOL Innovations ฝาสไลด์กระจก 2 บาน ลายเนื้อสดสีขาว เย็นจัด คุ้มค่า มั่นใจการใช้งาน ถาดสแตนเลสครบ",
                ImageUrl     = "/images/fridges/fridge_03.jpg",
                WidthCm      = 160, HeightCm = 92, DepthCm = 78,
                CapacityL    = 500,
                StartPrice   = 12000,
                CurrentPrice = 12000,
                BuyNowPrice  = 25000,
                MinIncrement = 500,
                BidCount     = 0,
                StartAt      = now.AddHours(2),
                EndAt        = now.AddDays(3),
                Status       = "soon",
                CreatedAt    = now,
            },

            // 4 ─ ตู้แช่ลายสิงหาอาหารสด สีแดง
            new()
            {
                Name         = "ตู้แช่ฝาสไลด์กระจก ลายสิงหาอาหารสด สีแดง",
                Brand        = "ไม่ระบุยี่ห้อ",
                Type         = "ตู้แช่อาหารสด",
                Condition    = "ดี",
                Description  = "ตู้แช่ฝาสไลด์กระจก 2 บาน สติ๊กเกอร์ลายสิงหาอาหารสด (ไก่ หมู เนื้อ กุ้ง หมึก) พื้นสีแดงสดใส ขนาดกลาง-ใหญ่ ถาดสแตนเลสครบชุด",
                ImageUrl     = "/images/fridges/fridge_04.jpg",
                WidthCm      = 140, HeightCm = 88, DepthCm = 72,
                CapacityL    = 380,
                StartPrice   = 7500,
                CurrentPrice = 10500,
                BuyNowPrice  = null,
                MinIncrement = 200,
                BidCount     = 15,
                StartAt      = now.AddDays(-3),
                EndAt        = now.AddHours(2),
                Status       = "ending",
                CreatedAt    = now.AddDays(-3),
            },

            // 5 ─ ตู้แช่ LA GLACE สีขาว
            new()
            {
                Name         = "ตู้แช่ฝาสไลด์กระจก LA GLACE Fruit Ice Cream Pop",
                Brand        = "LA GLACE",
                Type         = "ตู้แช่ไอศกรีม",
                Condition    = "ดี",
                Description  = "ตู้แช่ LA GLACE ฝาสไลด์กระจก 2 บาน ลายผลไม้หลากสีสันสดใส สีขาว พร้อมถาดสแตนเลส สภาพใช้งานได้ดี",
                ImageUrl     = "/images/fridges/fridge_05.jpg",
                WidthCm      = 125, HeightCm = 85, DepthCm = 65,
                CapacityL    = 300,
                StartPrice   = 5500,
                CurrentPrice = 6800,
                BuyNowPrice  = 12000,
                MinIncrement = 200,
                BidCount     = 7,
                StartAt      = now.AddDays(-1),
                EndAt        = now.AddHours(28),
                Status       = "active",
                CreatedAt    = now.AddDays(-1),
            },

            // 6 ─ ตู้แช่ FROZEN MEAT ดีไซน์มินิมอล
            new()
            {
                Name         = "ตู้แช่ฝาสไลด์กระจก FROZEN MEAT ดีไซน์สะอาด",
                Brand        = "ไม่ระบุยี่ห้อ",
                Type         = "ตู้แช่แข็งฝาสไลด์",
                Condition    = "ดีมาก",
                Description  = "ตู้แช่ FROZEN MEAT ฝาสไลด์กระจก 2 บาน ดีไซน์มินิมอล สีขาว-เขียว เนื้อสด สะอาด ปลอดภัย คงอุณหภูมิ -18°C ถาดสแตนเลส 12 ช่อง",
                ImageUrl     = "/images/fridges/fridge_06.jpg",
                WidthCm      = 155, HeightCm = 90, DepthCm = 76,
                CapacityL    = 450,
                StartPrice   = 11000,
                CurrentPrice = 14000,
                BuyNowPrice  = 22000,
                MinIncrement = 500,
                BidCount     = 9,
                StartAt      = now.AddDays(-2),
                EndAt        = now.AddHours(36),
                Status       = "active",
                CreatedAt    = now.AddDays(-2),
            },

            // 7 ─ ตู้แช่ Fruity วานิลา สีชมพู
            new()
            {
                Name         = "ตู้แช่ฝาสไลด์กระจก Fruity วานิลา Ice Cream POP POP สีชมพู",
                Brand        = "Fruty วานิลา",
                Type         = "ตู้แช่ไอศกรีม",
                Condition    = "ดี",
                Description  = "ตู้แช่ฝาสไลด์กระจก สีชมพูสดใส ลายการ์ตูนน่ารัก Fruity วานิลา Ice Cream POP POP เหมาะขายหน้าร้านหรือตลาด",
                ImageUrl     = "/images/fridges/fridge_07.jpg",
                WidthCm      = 130, HeightCm = 87, DepthCm = 68,
                CapacityL    = 320,
                StartPrice   = 6000,
                CurrentPrice = 7200,
                BuyNowPrice  = 13500,
                MinIncrement = 200,
                BidCount     = 6,
                StartAt      = now.AddDays(-1),
                EndAt        = now.AddHours(48),
                Status       = "active",
                CreatedAt    = now.AddDays(-1),
            },

            // 8 ─ ตู้แช่ ไอยรา FRUITY สีเขียวอ่อน (เล็กกว่า)
            new()
            {
                Name         = "ตู้แช่ฝาสไลด์กระจก ไอยรา FRUITY ICE CREAM POP สีเขียวอ่อน",
                Brand        = "ไอยรา",
                Type         = "ตู้แช่ไอศกรีม",
                Condition    = "พอใช้",
                Description  = "ตู้แช่ไอยรา FRUITY ICE CREAM POP ฝาสไลด์กระจก สีเขียวอ่อน ขนาดกะทัดรัด เหมาะสำหรับร้านขนาดเล็ก มีรอยใช้งานบ้างแต่ทำงานดี",
                ImageUrl     = "/images/fridges/fridge_08.jpg",
                WidthCm      = 110, HeightCm = 83, DepthCm = 60,
                CapacityL    = 240,
                StartPrice   = 4500,
                CurrentPrice = 4500,
                BuyNowPrice  = 9000,
                MinIncrement = 200,
                BidCount     = 0,
                StartAt      = now.AddHours(6),
                EndAt        = now.AddDays(4),
                Status       = "soon",
                CreatedAt    = now,
            },

            // 9 ─ ตู้แช่ FRUITY สีชมพูอ่อน/ลาเวนเดอร์
            new()
            {
                Name         = "ตู้แช่ฝาสไลด์กระจก FRUITY ICE CREAM POP สีชมพูอ่อน",
                Brand        = "ไม่ระบุยี่ห้อ",
                Type         = "ตู้แช่ไอศกรีม",
                Condition    = "ดี",
                Description  = "ตู้แช่ FRUITY ICE CREAM POP ฝาสไลด์กระจก 2 บาน สีชมพูอ่อนพาสเทล ลายผลไม้หวานน่ารัก ถาดสแตนเลสครบ ขนาดกลาง",
                ImageUrl     = "/images/fridges/fridge_09.jpg",
                WidthCm      = 135, HeightCm = 86, DepthCm = 70,
                CapacityL    = 340,
                StartPrice   = 6800,
                CurrentPrice = 8400,
                BuyNowPrice  = 15000,
                MinIncrement = 200,
                BidCount     = 5,
                StartAt      = now.AddDays(-1),
                EndAt        = now.AddHours(22),
                Status       = "active",
                CreatedAt    = now.AddDays(-1),
            },

            // 10 ─ ตู้แช่นมตั้งพื้น (อ้างอิงรูป fridge_01 มุมอื่น หรือรูปที่เพิ่มเติม)
            new()
            {
                Name         = "ตู้แช่ฝาสไลด์กระจก Multi-tray ขนาดใหญ่พิเศษ",
                Brand        = "ไม่ระบุยี่ห้อ",
                Type         = "ตู้แช่แข็งฝาสไลด์",
                Condition    = "ดีมาก",
                Description  = "ตู้แช่ฝาสไลด์กระจก 3 บาน ขนาดใหญ่พิเศษ ถาดสแตนเลส 16 ช่อง เหมาะสำหรับร้านค้าขนาดกลาง-ใหญ่ ระบบความเย็นทำงานสมบูรณ์",
                ImageUrl     = "/images/fridges/fridge_10.jpg",
                WidthCm      = 180, HeightCm = 95, DepthCm = 80,
                CapacityL    = 600,
                StartPrice   = 15000,
                CurrentPrice = 18500,
                BuyNowPrice  = 32000,
                MinIncrement = 500,
                BidCount     = 11,
                StartAt      = now.AddDays(-3),
                EndAt        = now.AddHours(12),
                Status       = "ending",
                CreatedAt    = now.AddDays(-3),
            },
        };

        // ─── Seed bid history ────────────────────────────────────
        var bidderNames = new[] { "คุณสมชาย", "คุณมานี", "คุณวิชัย", "คุณสุดา", "คุณอนุชา",
                                  "คุณพรทิพย์", "คุณธนกร", "คุณศิริพร", "คุณนิรันดร์", "คุณลลิตา" };
        var rng = new Random(99);

        foreach (var listing in listings.Where(l => l.BidCount > 0))
        {
            var basePrice = listing.StartPrice;
            for (int i = 0; i < listing.BidCount; i++)
            {
                basePrice += rng.Next(200, 1000);
                listing.Bids.Add(new BidRecord
                {
                    BidderName = bidderNames[rng.Next(bidderNames.Length)],
                    Amount     = basePrice,
                    PlacedAt   = listing.StartAt.AddMinutes(rng.Next(10, 2880)),
                    IsWinning  = i == listing.BidCount - 1
                });
            }
        }

        db.FridgeListings.AddRange(listings);
        await db.SaveChangesAsync();
        } // end if (!FridgeListings.AnyAsync)

        // ── Seed Admin Role + User ─────────────────────────────
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<AppUser>>();

        if (!await roleManager.RoleExistsAsync("Admin"))
            await roleManager.CreateAsync(new IdentityRole("Admin"));

        const string adminEmail = "admin@3king.com";
        if (await userManager.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new AppUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                DisplayName = "Admin",
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(admin, "admin1234");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
        }
    }
}
