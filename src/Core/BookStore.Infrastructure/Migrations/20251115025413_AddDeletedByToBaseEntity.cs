using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookStore.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDeletedByToBaseEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                schema: "dbo",
                table: "Sales",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                comment: "Usuário que deletou o registro logicamente");

            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                schema: "dbo",
                table: "Customers",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                comment: "Usuário que deletou o registro logicamente");

            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                schema: "dbo",
                table: "Books",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                comment: "Usuário que deletou o registro logicamente");

            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                schema: "dbo",
                table: "Authors",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                comment: "Usuário que deletou o registro logicamente");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeletedBy",
                schema: "dbo",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                schema: "dbo",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                schema: "dbo",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                schema: "dbo",
                table: "Authors");
        }
    }
}
