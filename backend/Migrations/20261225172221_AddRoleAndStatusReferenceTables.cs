using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddRoleAndStatusReferenceTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "print_orders_status_check",
                table: "print_orders");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "print_orders",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_roles", x => x.code);
                });

            migrationBuilder.CreateTable(
                name: "statuses",
                columns: table => new
                {
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_statuses", x => x.code);
                });

            migrationBuilder.InsertData(
                table: "roles",
                column: "code",
                values: new object[]
                {
                    "Manager",
                    "Printer",
                    "ProductionManager"
                });

            migrationBuilder.InsertData(
                table: "statuses",
                column: "code",
                values: new object[]
                {
                    "Cancelled",
                    "Closed",
                    "InProgress",
                    "New"
                });

            migrationBuilder.CreateIndex(
                name: "IX_users_role",
                table: "users",
                column: "role");

            migrationBuilder.AddForeignKey(
                name: "FK_print_orders_statuses_status",
                table: "print_orders",
                column: "status",
                principalTable: "statuses",
                principalColumn: "code");

            migrationBuilder.AddForeignKey(
                name: "FK_users_roles_role",
                table: "users",
                column: "role",
                principalTable: "roles",
                principalColumn: "code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_print_orders_statuses_status",
                table: "print_orders");

            migrationBuilder.DropForeignKey(
                name: "FK_users_roles_role",
                table: "users");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.DropTable(
                name: "statuses");

            migrationBuilder.DropIndex(
                name: "IX_users_role",
                table: "users");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "print_orders",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AddCheckConstraint(
                name: "print_orders_status_check",
                table: "print_orders",
                sql: "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
        }
    }
}
