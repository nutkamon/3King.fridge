using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _3King.fridge.Migrations
{
    /// <inheritdoc />
    public partial class AddBidUserId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "BidRecords",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserId",
                table: "BidRecords");
        }
    }
}
