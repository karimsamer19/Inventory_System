using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserModule.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RefreshTokenToDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RefreshToken_RefreshToken_ReplacedByTokenId",
                table: "RefreshToken");

            migrationBuilder.DropForeignKey(
                name: "FK_rolesPemessions_permissions_PermissionId",
                table: "rolesPemessions");

            migrationBuilder.DropForeignKey(
                name: "FK_rolesPemessions_roles_RoleId",
                table: "rolesPemessions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_rolesPemessions",
                table: "rolesPemessions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_permissions",
                table: "permissions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RefreshToken",
                table: "RefreshToken");

            migrationBuilder.RenameTable(
                name: "rolesPemessions",
                newName: "RolesPemessions");

            migrationBuilder.RenameTable(
                name: "permissions",
                newName: "Permissions");

            migrationBuilder.RenameTable(
                name: "RefreshToken",
                newName: "RefreshTokens");

            migrationBuilder.RenameIndex(
                name: "IX_rolesPemessions_RoleId",
                table: "RolesPemessions",
                newName: "IX_RolesPemessions_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_rolesPemessions_PermissionId",
                table: "RolesPemessions",
                newName: "IX_RolesPemessions_PermissionId");

            migrationBuilder.RenameIndex(
                name: "IX_RefreshToken_ReplacedByTokenId",
                table: "RefreshTokens",
                newName: "IX_RefreshTokens_ReplacedByTokenId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RolesPemessions",
                table: "RolesPemessions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Permissions",
                table: "Permissions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RefreshTokens",
                table: "RefreshTokens",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RefreshTokens_RefreshTokens_ReplacedByTokenId",
                table: "RefreshTokens",
                column: "ReplacedByTokenId",
                principalTable: "RefreshTokens",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RolesPemessions_Permissions_PermissionId",
                table: "RolesPemessions",
                column: "PermissionId",
                principalTable: "Permissions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RolesPemessions_roles_RoleId",
                table: "RolesPemessions",
                column: "RoleId",
                principalTable: "roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RefreshTokens_RefreshTokens_ReplacedByTokenId",
                table: "RefreshTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_RolesPemessions_Permissions_PermissionId",
                table: "RolesPemessions");

            migrationBuilder.DropForeignKey(
                name: "FK_RolesPemessions_roles_RoleId",
                table: "RolesPemessions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RolesPemessions",
                table: "RolesPemessions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Permissions",
                table: "Permissions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RefreshTokens",
                table: "RefreshTokens");

            migrationBuilder.RenameTable(
                name: "RolesPemessions",
                newName: "rolesPemessions");

            migrationBuilder.RenameTable(
                name: "Permissions",
                newName: "permissions");

            migrationBuilder.RenameTable(
                name: "RefreshTokens",
                newName: "RefreshToken");

            migrationBuilder.RenameIndex(
                name: "IX_RolesPemessions_RoleId",
                table: "rolesPemessions",
                newName: "IX_rolesPemessions_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_RolesPemessions_PermissionId",
                table: "rolesPemessions",
                newName: "IX_rolesPemessions_PermissionId");

            migrationBuilder.RenameIndex(
                name: "IX_RefreshTokens_ReplacedByTokenId",
                table: "RefreshToken",
                newName: "IX_RefreshToken_ReplacedByTokenId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_rolesPemessions",
                table: "rolesPemessions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_permissions",
                table: "permissions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RefreshToken",
                table: "RefreshToken",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RefreshToken_RefreshToken_ReplacedByTokenId",
                table: "RefreshToken",
                column: "ReplacedByTokenId",
                principalTable: "RefreshToken",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_rolesPemessions_permissions_PermissionId",
                table: "rolesPemessions",
                column: "PermissionId",
                principalTable: "permissions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_rolesPemessions_roles_RoleId",
                table: "rolesPemessions",
                column: "RoleId",
                principalTable: "roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
