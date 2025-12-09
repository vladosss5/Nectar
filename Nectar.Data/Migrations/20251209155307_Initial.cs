using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nectar.Data.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "photos",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    entitytype = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    entityid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    filename = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    contenttype = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    sortorder = table.Column<int>(type: "integer", nullable: false),
                    ismain = table.Column<bool>(type: "boolean", nullable: false),
                    createddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    filedata = table.Column<byte[]>(type: "bytea", nullable: false),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_photos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "employees",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    login = table.Column<string>(type: "text", nullable: false),
                    passwordhash = table.Column<string>(type: "text", nullable: false),
                    salt = table.Column<string>(type: "text", nullable: true),
                    firstname = table.Column<string>(type: "text", nullable: false),
                    lastname = table.Column<string>(type: "text", nullable: false),
                    middlename = table.Column<string>(type: "text", nullable: true),
                    role = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    photoid = table.Column<string>(type: "text", nullable: true),
                    contractid = table.Column<string>(type: "text", nullable: true),
                    fired = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_employees", x => x.id);
                    table.ForeignKey(
                        name: "FK_employees_photos_contractid",
                        column: x => x.contractid,
                        principalTable: "photos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_employees_photos_photoid",
                        column: x => x.photoid,
                        principalTable: "photos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "products",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    price = table.Column<decimal>(type: "numeric", nullable: false),
                    photoid = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_products", x => x.id);
                    table.ForeignKey(
                        name: "FK_products_photos_photoid",
                        column: x => x.photoid,
                        principalTable: "photos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "orders",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    place = table.Column<string>(type: "text", nullable: false),
                    price = table.Column<decimal>(type: "numeric", nullable: false),
                    countclient = table.Column<int>(type: "integer", nullable: false),
                    creationdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    paymenttype = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    idgarcon = table.Column<string>(type: "text", nullable: true),
                    idcook = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_orders", x => x.id);
                    table.ForeignKey(
                        name: "FK_orders_employees_idcook",
                        column: x => x.idcook,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_orders_employees_idgarcon",
                        column: x => x.idgarcon,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "orderproducts",
                columns: table => new
                {
                    idproduct = table.Column<string>(type: "text", nullable: false),
                    idorder = table.Column<string>(type: "text", nullable: false),
                    count = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_orderproducts", x => new { x.idorder, x.idproduct });
                    table.ForeignKey(
                        name: "FK_orderproducts_orders_idorder",
                        column: x => x.idorder,
                        principalTable: "orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_orderproducts_products_idproduct",
                        column: x => x.idproduct,
                        principalTable: "products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_employees_contractid",
                table: "employees",
                column: "contractid");

            migrationBuilder.CreateIndex(
                name: "IX_employees_lastname_firstname",
                table: "employees",
                columns: new[] { "lastname", "firstname" });

            migrationBuilder.CreateIndex(
                name: "IX_employees_login",
                table: "employees",
                column: "login",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_employees_photoid",
                table: "employees",
                column: "photoid");

            migrationBuilder.CreateIndex(
                name: "IX_orderproducts_idorder",
                table: "orderproducts",
                column: "idorder");

            migrationBuilder.CreateIndex(
                name: "IX_orderproducts_idproduct",
                table: "orderproducts",
                column: "idproduct");

            migrationBuilder.CreateIndex(
                name: "IX_orders_creationdate",
                table: "orders",
                column: "creationdate");

            migrationBuilder.CreateIndex(
                name: "IX_orders_idcook",
                table: "orders",
                column: "idcook");

            migrationBuilder.CreateIndex(
                name: "IX_orders_idgarcon",
                table: "orders",
                column: "idgarcon");

            migrationBuilder.CreateIndex(
                name: "IX_orders_status",
                table: "orders",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_photos_entityid",
                table: "photos",
                column: "entityid");

            migrationBuilder.CreateIndex(
                name: "IX_photos_entitytype_entityid",
                table: "photos",
                columns: new[] { "entitytype", "entityid" });

            migrationBuilder.CreateIndex(
                name: "IX_photos_isdeleted",
                table: "photos",
                column: "isdeleted");

            migrationBuilder.CreateIndex(
                name: "IX_photos_ismain",
                table: "photos",
                column: "ismain");

            migrationBuilder.CreateIndex(
                name: "IX_products_name",
                table: "products",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "IX_products_photoid",
                table: "products",
                column: "photoid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "orderproducts");

            migrationBuilder.DropTable(
                name: "orders");

            migrationBuilder.DropTable(
                name: "products");

            migrationBuilder.DropTable(
                name: "employees");

            migrationBuilder.DropTable(
                name: "photos");
        }
    }
}
