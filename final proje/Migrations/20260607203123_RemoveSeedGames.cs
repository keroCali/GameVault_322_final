using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace final_proje.Migrations
{
    /// <inheritdoc />
    public partial class RemoveSeedGames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 12);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Games",
                columns: new[] { "Id", "ApiGameId", "CoverImageUrl", "Description", "GenreId", "Platform", "ReleaseYear", "Title" },
                values: new object[,]
                {
                    { 1, null, "/images/witcher3.jpg", "Açık dünya aksiyon RPG oyunu. Geralt of Rivia olarak fantastik bir dünyada maceraya atılın.", 3, "PC", 2015, "The Witcher 3: Wild Hunt" },
                    { 2, null, "/images/rdr2.jpg", "Rockstar Games'in epik western macera oyunu.", 2, "PC", 2018, "Red Dead Redemption 2" },
                    { 3, null, "/images/gtav.jpg", "Los Santos şehrinde geçen açık dünya aksiyon-macera oyunu.", 1, "PC", 2013, "GTA V" },
                    { 4, null, "/images/minecraft.jpg", "Sınırsız yaratıcılık sunan sandbox oyunu.", 8, "PC", 2011, "Minecraft" },
                    { 5, null, "/images/darksouls3.jpg", "Zorlu aksiyon RPG deneyimi.", 3, "PC", 2016, "Dark Souls III" },
                    { 6, null, "/images/fifa24.jpg", "EA Sports'un popüler futbol simülasyonu.", 5, "PlayStation", 2023, "FIFA 24" },
                    { 7, null, "/images/re4.jpg", "Klasik hayatta kalma-korku oyununun yeniden yapımı.", 7, "PC", 2023, "Resident Evil 4 Remake" },
                    { 8, null, "/images/civ6.jpg", "Medeniyetinizi kurun ve dünyaya hükmedin.", 4, "PC", 2016, "Civilization VI" },
                    { 9, null, "/images/portal2.jpg", "Bulmaca-platform oyunu. GLaDOS ile yeniden karşılaşın.", 6, "PC", 2011, "Portal 2" },
                    { 10, null, "/images/forza5.jpg", "Meksika'da geçen açık dünya yarış oyunu.", 9, "Xbox", 2021, "Forza Horizon 5" },
                    { 11, null, "/images/eldenring.jpg", "FromSoftware ve George R.R. Martin işbirliğiyle oluşturulan açık dünya RPG.", 3, "PC", 2022, "Elden Ring" },
                    { 12, null, "/images/gowr.jpg", "Kratos ve Atreus'un İskandinav mitolojisindeki destansı yolculuğu.", 1, "PlayStation", 2022, "God of War Ragnarök" }
                });
        }
    }
}
