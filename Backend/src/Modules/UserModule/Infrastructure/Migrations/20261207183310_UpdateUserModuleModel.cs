using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserModule.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateUserModuleModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDefault",
                table: "roles",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDefault",
                table: "roles");
        }
    }
}
