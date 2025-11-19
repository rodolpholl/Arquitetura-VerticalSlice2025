using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookStore.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.CreateTable(
                name: "Authors",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "Nome do autor"),
                    Biography = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true, comment: "Biografia do autor"),
                    BirthDate = table.Column<DateTime>(type: "date", nullable: true, comment: "Data de nascimento do autor"),
                    Nationality = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "Nacionalidade do autor"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Data de criação do registro"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Data da última atualização do registro"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Indica se o registro foi excluído logicamente"),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Data da exclusão lógica do registro"),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "Usuário que criou o registro"),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "Usuário que atualizou o registro pela última vez")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Authors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "Nome completo do cliente"),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "Endereço completo do cliente"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Data de criação do registro"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Data da última atualização do registro"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Indica se o registro foi excluído logicamente"),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Data da exclusão lógica do registro"),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "Usuário que criou o registro"),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "Usuário que atualizou o registro pela última vez")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Books",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false, comment: "Título do livro"),
                    Stock = table.Column<int>(type: "int", nullable: false, defaultValue: 0, comment: "Quantidade em estoque"),
                    PublishedDate = table.Column<DateTime>(type: "date", nullable: true, comment: "Data de publicação do livro"),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true, comment: "Descrição do livro"),
                    AuthorId = table.Column<int>(type: "int", nullable: false, comment: "Identificador do autor do livro"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Data de criação do registro"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Data da última atualização do registro"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Indica se o registro foi excluído logicamente"),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Data da exclusão lógica do registro"),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "Usuário que criou o registro"),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "Usuário que atualizou o registro pela última vez")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Books_Authors",
                        column: x => x.AuthorId,
                        principalSchema: "dbo",
                        principalTable: "Authors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Sales",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "Identificador único da venda")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Quantity = table.Column<int>(type: "int", nullable: false, defaultValue: 1, comment: "Quantidade de livros vendidos"),
                    SaleDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Data e hora da venda"),
                    CustomerId = table.Column<int>(type: "int", nullable: false, comment: "Identificador do cliente"),
                    BookId = table.Column<int>(type: "int", nullable: false, comment: "Identificador do livro vendido"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Data de criação do registro"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Data da última atualização do registro"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Indica se o registro foi excluído logicamente"),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Data da exclusão lógica do registro"),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "Usuário que criou o registro"),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "Usuário que atualizou o registro pela última vez")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sales", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sales_Books",
                        column: x => x.BookId,
                        principalSchema: "dbo",
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Sales_Customers",
                        column: x => x.CustomerId,
                        principalSchema: "dbo",
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Authors_Name",
                schema: "dbo",
                table: "Authors",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Authors_Nationality",
                schema: "dbo",
                table: "Authors",
                column: "Nationality");

            migrationBuilder.CreateIndex(
                name: "IX_Books_Author_PublishedDate",
                schema: "dbo",
                table: "Books",
                columns: new[] { "AuthorId", "PublishedDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Books_AuthorId",
                schema: "dbo",
                table: "Books",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_Books_Title",
                schema: "dbo",
                table: "Books",
                column: "Title");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_Name",
                schema: "dbo",
                table: "Customers",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_Book_SaleDate",
                schema: "dbo",
                table: "Sales",
                columns: new[] { "BookId", "SaleDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Sales_BookId",
                schema: "dbo",
                table: "Sales",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_Customer_SaleDate",
                schema: "dbo",
                table: "Sales",
                columns: new[] { "CustomerId", "SaleDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Sales_CustomerId",
                schema: "dbo",
                table: "Sales",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_SaleDate",
                schema: "dbo",
                table: "Sales",
                column: "SaleDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Sales",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Books",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Customers",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Authors",
                schema: "dbo");
        }
    }
}
