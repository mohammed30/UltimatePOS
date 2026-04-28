using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace UltimatePOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMoreProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Barcode", "CategoryId", "ImagePath", "NameAr", "NameEn", "Price", "SKU", "StockQuantity" },
                values: new object[,]
                {
                    { 7, null, 2, null, "ببسي 1 لتر", "Pepsi 1L", 2.00m, "BEV003", 30 },
                    { 8, null, 2, null, "سفن أب 500 مل", "Seven Up 500ml", 1.50m, "BEV004", 40 },
                    { 9, null, 2, null, "مياه معدنية 1.5 لتر", "Mineral Water 1.5L", 1.00m, "BEV005", 100 },
                    { 10, null, 2, null, "عصير تفاح 1 لتر", "Apple Juice 1L", 3.50m, "BEV006", 20 },
                    { 11, null, 2, null, "عصير برتقال 1 لتر", "Orange Juice 1L", 3.50m, "BEV007", 25 },
                    { 12, null, 2, null, "حبوب قهوة 250 جرام", "Coffee Beans 250g", 8.00m, "BEV008", 15 },
                    { 13, null, 2, null, "علبة شاي أخضر", "Green Tea Box", 5.00m, "BEV009", 50 },
                    { 14, null, 2, null, "حليب 1 لتر", "Milk 1L", 2.50m, "BEV010", 12 },
                    { 15, null, 3, null, "لوح شوكولاتة", "Chocolate Bar", 2.50m, "SNK003", 45 },
                    { 16, null, 3, null, "بسكويت", "Biscuits Pack", 3.00m, "SNK004", 20 },
                    { 17, null, 3, null, "فول سوداني 100 جرام", "Peanuts 100g", 1.50m, "SNK005", 60 },
                    { 18, null, 3, null, "كيس فشار", "Popcorn Bag", 2.00m, "SNK006", 25 },
                    { 19, null, 3, null, "كب كيك", "Cupcake", 1.20m, "SNK007", 15 },
                    { 20, null, 3, null, "لوح فواكه", "Fruit Bar", 2.00m, "SNK008", 30 },
                    { 21, null, 3, null, "حلوى جيلي", "Gummy Bears", 1.80m, "SNK009", 40 },
                    { 22, null, 3, null, "بريتزل", "Pretzels", 2.20m, "SNK010", 18 },
                    { 23, null, 4, null, "سكر 2 كيلو", "Sugar 2kg", 3.50m, "GRC003", 25 },
                    { 24, null, 4, null, "أرز 5 كيلو", "Rice 5kg", 9.00m, "GRC004", 10 },
                    { 25, null, 4, null, "مكرونة 500 جرام", "Pasta 500g", 1.50m, "GRC005", 40 },
                    { 26, null, 4, null, "معجون طماطم", "Tomato Paste", 0.80m, "GRC006", 50 },
                    { 27, null, 4, null, "ملح 1 كيلو", "Salt 1kg", 0.50m, "GRC007", 100 },
                    { 28, null, 4, null, "عدس 1 كيلو", "Lentils 1kg", 4.00m, "GRC008", 20 },
                    { 29, null, 4, null, "دقيق 2 كيلو", "Flour 2kg", 3.00m, "GRC009", 30 },
                    { 30, null, 4, null, "شاي 100 فتلة", "Tea Bags 100s", 4.50m, "GRC010", 15 },
                    { 35, null, 1, null, "صابون", "Bar Soap", 1.20m, "GEN001", 47 },
                    { 36, null, 1, null, "معجون أسنان", "Toothpaste", 3.00m, "GEN002", 20 },
                    { 37, null, 1, null, "شامبو", "Shampoo", 5.50m, "GEN003", 15 },
                    { 38, null, 1, null, "منظف غسيل 1 كيلو", "Detergent 1kg", 6.00m, "GEN004", 10 },
                    { 39, null, 1, null, "ورق تواليت 4 رول", "Toilet Paper 4pk", 2.50m, "GEN005", 30 },
                    { 40, null, 1, null, "إسفنج", "Sponge", 1.00m, "GEN006", 50 },
                    { 41, null, 1, null, "بطاريات AA 4 حبات", "Battery AA 4pk", 4.00m, "GEN007", 12 },
                    { 42, null, 1, null, "علبة كبريت", "Matches Box", 0.50m, "GEN008", 100 },
                    { 43, null, 1, null, "باكت شموع", "Candle Pack", 3.00m, "GEN009", 10 },
                    { 44, null, 1, null, "أكياس نفايات", "Trash Bags", 2.00m, "GEN010", 25 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 44);
        }
    }
}
