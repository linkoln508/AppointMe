using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppointMe.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAppointmentForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "ix_appointments_business_id",
                table: "appointments",
                column: "business_id");

            migrationBuilder.CreateIndex(
                name: "ix_appointments_customer_id",
                table: "appointments",
                column: "customer_id");

            migrationBuilder.CreateIndex(
                name: "ix_appointments_service_id",
                table: "appointments",
                column: "service_id");

            migrationBuilder.AddForeignKey(
                name: "fk_appointments_businesses_business_id",
                table: "appointments",
                column: "business_id",
                principalTable: "businesses",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_appointments_services_service_id",
                table: "appointments",
                column: "service_id",
                principalTable: "services",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_appointments_users_customer_id",
                table: "appointments",
                column: "customer_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_appointments_businesses_business_id",
                table: "appointments");

            migrationBuilder.DropForeignKey(
                name: "fk_appointments_services_service_id",
                table: "appointments");

            migrationBuilder.DropForeignKey(
                name: "fk_appointments_users_customer_id",
                table: "appointments");

            migrationBuilder.DropIndex(
                name: "ix_appointments_business_id",
                table: "appointments");

            migrationBuilder.DropIndex(
                name: "ix_appointments_customer_id",
                table: "appointments");

            migrationBuilder.DropIndex(
                name: "ix_appointments_service_id",
                table: "appointments");
        }
    }
}
