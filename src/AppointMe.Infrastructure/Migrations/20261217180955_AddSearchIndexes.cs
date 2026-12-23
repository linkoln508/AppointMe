using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppointMe.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSearchIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_appointments_business_id",
                table: "appointments");

            migrationBuilder.DropIndex(
                name: "ix_appointments_customer_id",
                table: "appointments");

            migrationBuilder.CreateIndex(
                name: "ix_appointments_business_id_start_time",
                table: "appointments",
                columns: new[] { "business_id", "start_time" });

            migrationBuilder.CreateIndex(
                name: "ix_appointments_customer_id_start_time",
                table: "appointments",
                columns: new[] { "customer_id", "start_time" });

            migrationBuilder.Sql("CREATE INDEX ix_businesses_lower_city ON businesses (lower(city));");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP INDEX IF EXISTS ix_businesses_lower_city;");

            migrationBuilder.DropIndex(
                name: "ix_appointments_business_id_start_time",
                table: "appointments");

            migrationBuilder.DropIndex(
                name: "ix_appointments_customer_id_start_time",
                table: "appointments");

            migrationBuilder.CreateIndex(
                name: "ix_appointments_business_id",
                table: "appointments",
                column: "business_id");

            migrationBuilder.CreateIndex(
                name: "ix_appointments_customer_id",
                table: "appointments",
                column: "customer_id");
        }
    }
}
