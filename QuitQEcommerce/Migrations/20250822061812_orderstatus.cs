using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuitQEcommerce.Migrations
{
    /// <inheritdoc />
    public partial class orderstatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderStatusMasters_StatusMasters_Status",
                table: "OrderStatusMasters");

            migrationBuilder.DropIndex(
                name: "IX_OrderStatusMasters_Status",
                table: "OrderStatusMasters");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "OrderStatusMasters");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "OrderStatusMasters",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "OrderStatusMasters",
                keyColumn: "StatusId",
                keyValue: 1,
                column: "Status",
                value: 3);

            migrationBuilder.UpdateData(
                table: "OrderStatusMasters",
                keyColumn: "StatusId",
                keyValue: 2,
                column: "Status",
                value: 1);

            migrationBuilder.UpdateData(
                table: "OrderStatusMasters",
                keyColumn: "StatusId",
                keyValue: 3,
                column: "Status",
                value: 1);

            migrationBuilder.UpdateData(
                table: "OrderStatusMasters",
                keyColumn: "StatusId",
                keyValue: 4,
                column: "Status",
                value: 1);

            migrationBuilder.UpdateData(
                table: "OrderStatusMasters",
                keyColumn: "StatusId",
                keyValue: 5,
                column: "Status",
                value: 2);

            migrationBuilder.UpdateData(
                table: "OrderStatusMasters",
                keyColumn: "StatusId",
                keyValue: 6,
                column: "Status",
                value: 2);

            migrationBuilder.CreateIndex(
                name: "IX_OrderStatusMasters_Status",
                table: "OrderStatusMasters",
                column: "Status");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderStatusMasters_StatusMasters_Status",
                table: "OrderStatusMasters",
                column: "Status",
                principalTable: "StatusMasters",
                principalColumn: "StatusId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
