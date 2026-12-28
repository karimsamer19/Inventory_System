using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserModule.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RefactorPermissionsToRoleArray : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<List<string>>(
                name: "Permissions",
                table: "roles",
                type: "text[]",
                nullable: false,
                defaultValue: new List<string>());

            migrationBuilder.Sql("""
                DO $$
                DECLARE
                    unmapped text;
                BEGIN
                    SELECT string_agg(DISTINCT p."Title", ', ')
                    INTO unmapped
                    FROM "RolesPemessions" rp
                    INNER JOIN "Permissions" p ON p."Id" = rp."PermissionId"
                    WHERE p."Title" NOT IN (
                        'Users.View', 'Users.Create', 'Users.Update', 'Users.Delete',
                        'Roles.View', 'Roles.Create', 'Roles.Update', 'Roles.Delete', 'Roles.ManagePermissions',
                        'Permissions.View',
                        'Permissions.Create', 'Permissions.Update', 'Permissions.Delete',
                        'Permissions.Access', 'Roles.Access', 'Users.Access',
                        'Products.View', 'Products.Create', 'Products.Update', 'Products.Delete',
                        'Categories.View', 'Categories.Create', 'Categories.Update', 'Categories.Delete', 'Categories.ManageProducts',
                        'Brands.View', 'Brands.Create', 'Brands.Update', 'Brands.Delete', 'Brands.ManageProducts',
                        'UnitsOfMeasurement.View', 'UnitsOfMeasurement.Create', 'UnitsOfMeasurement.Update', 'UnitsOfMeasurement.Delete', 'UnitsOfMeasurement.ManageProducts'
                    );

                    IF unmapped IS NOT NULL THEN
                        RAISE EXCEPTION 'Unmapped permissions found in RolesPemessions: %', unmapped;
                    END IF;
                END $$;
                """);

            migrationBuilder.Sql("""
                UPDATE roles r
                SET "Permissions" = COALESCE(sub.perms, '{}')
                FROM (
                    SELECT
                        rp."RoleId",
                        array_agg(DISTINCT
                            CASE p."Title"
                                WHEN 'Users.View' THEN 'user.view'
                                WHEN 'Users.Create' THEN 'user.create'
                                WHEN 'Users.Update' THEN 'user.update'
                                WHEN 'Users.Delete' THEN 'user.delete'
                                WHEN 'Roles.View' THEN 'role.view'
                                WHEN 'Roles.Create' THEN 'role.create'
                                WHEN 'Roles.Update' THEN 'role.update'
                                WHEN 'Roles.Delete' THEN 'role.delete'
                                WHEN 'Roles.ManagePermissions' THEN 'role.manage_permissions'
                                WHEN 'Permissions.View' THEN 'permission.view'
                                WHEN 'Products.View' THEN 'product.view'
                                WHEN 'Products.Create' THEN 'product.create'
                                WHEN 'Products.Update' THEN 'product.update'
                                WHEN 'Products.Delete' THEN 'product.delete'
                                WHEN 'Categories.View' THEN 'category.view'
                                WHEN 'Categories.Create' THEN 'category.create'
                                WHEN 'Categories.Update' THEN 'category.update'
                                WHEN 'Categories.Delete' THEN 'category.delete'
                                WHEN 'Categories.ManageProducts' THEN 'category.manage_products'
                                WHEN 'Brands.View' THEN 'brand.view'
                                WHEN 'Brands.Create' THEN 'brand.create'
                                WHEN 'Brands.Update' THEN 'brand.update'
                                WHEN 'Brands.Delete' THEN 'brand.delete'
                                WHEN 'Brands.ManageProducts' THEN 'brand.manage_products'
                                WHEN 'UnitsOfMeasurement.View' THEN 'unit.view'
                                WHEN 'UnitsOfMeasurement.Create' THEN 'unit.create'
                                WHEN 'UnitsOfMeasurement.Update' THEN 'unit.update'
                                WHEN 'UnitsOfMeasurement.Delete' THEN 'unit.delete'
                                WHEN 'UnitsOfMeasurement.ManageProducts' THEN 'unit.manage_products'
                            END
                        ) AS perms
                    FROM "RolesPemessions" rp
                    INNER JOIN "Permissions" p ON p."Id" = rp."PermissionId"
                    WHERE p."Title" NOT IN (
                        'Permissions.Create', 'Permissions.Update', 'Permissions.Delete',
                        'Permissions.Access', 'Roles.Access', 'Users.Access'
                    )
                    GROUP BY rp."RoleId"
                ) sub
                WHERE r."Id" = sub."RoleId";
                """);

            migrationBuilder.DropTable(
                name: "RolesPemessions");

            migrationBuilder.DropTable(
                name: "Permissions");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Permissions",
                table: "roles");

            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Description = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Title = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RolesPemessions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PermissionId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoleId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolesPemessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RolesPemessions_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RolesPemessions_roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RolesPemessions_PermissionId",
                table: "RolesPemessions",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_RolesPemessions_RoleId",
                table: "RolesPemessions",
                column: "RoleId");
        }
    }
}
