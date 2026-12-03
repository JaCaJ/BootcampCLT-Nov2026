using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Productos.Infrastructure.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class ConfigStockMinimo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "config",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    stock_minimo = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_config", x => x.id);
                    table.CheckConstraint("ck_config_id", "id = 1");
                    table.CheckConstraint("ck_config_stock_minimo", "stock_minimo >= 0");
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "config",
                schema: "public");
        }
    }
}
