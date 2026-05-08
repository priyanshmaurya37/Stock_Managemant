using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stock_Management.Migrations
{
    /// <inheritdoc />
    public partial class AddInvoiceCounter : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='InvoiceCounter' AND xtype='U')
                CREATE TABLE [InvoiceCounter] (
                    [id] int NOT NULL IDENTITY,
                    [year] nvarchar(max) NOT NULL,
                    [lastNumber] int NOT NULL,
                    [Prefix] nvarchar(max) NOT NULL,
                    CONSTRAINT [PK_InvoiceCounter] PRIMARY KEY ([id])
                );
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InvoiceCounter");

            migrationBuilder.CreateTable(
                name: "InvoiceNumber",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Prefix = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    lastNumber = table.Column<int>(type: "int", nullable: false),
                    year = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvoiceNumber", x => x.id);
                });
        }
    }
}
