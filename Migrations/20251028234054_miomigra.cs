using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 

namespace GestionPedidos.Migrations
{
    /// <inheritdoc />
    public partial class miomigra : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Users_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Category", "CreatedAt", "Description", "IsActive", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { 1, "Electrónicos", new DateTime(2025, 9, 28, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6820), "Laptop Dell Inspiron 15 con procesador Intel i5, 8GB RAM, 256GB SSD", true, "Laptop Dell Inspiron 15", 850.00m, 10 },
                    { 2, "Accesorios", new DateTime(2025, 9, 30, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6823), "Mouse inalámbrico ergonómico con sensor óptico de alta precisión", true, "Mouse Inalámbrico", 25.99m, 50 },
                    { 3, "Accesorios", new DateTime(2025, 10, 2, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6824), "Teclado mecánico con iluminación RGB y switches Cherry MX", true, "Teclado Mecánico RGB", 89.99m, 25 },
                    { 4, "Electrónicos", new DateTime(2025, 10, 4, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6826), "Monitor LED Full HD de 24 pulgadas con tecnología IPS", true, "Monitor LED 24 pulgadas", 180.00m, 15 },
                    { 5, "Electrónicos", new DateTime(2025, 10, 6, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6828), "Smartphone con pantalla de 6.4 pulgadas, 128GB almacenamiento", true, "Smartphone Samsung Galaxy", 650.00m, 8 },
                    { 6, "Accesorios", new DateTime(2025, 10, 8, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6829), "Auriculares inalámbricos con cancelación de ruido activa", true, "Auriculares Bluetooth", 120.00m, 30 },
                    { 7, "Electrónicos", new DateTime(2025, 10, 10, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6831), "Tablet con pantalla de 10 pulgadas, 4GB RAM, 64GB almacenamiento", true, "Tablet Android 10 pulgadas", 280.00m, 12 },
                    { 8, "Accesorios", new DateTime(2025, 10, 12, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6832), "Cámara web HD 1080p con micrófono incorporado", true, "Webcam HD", 45.99m, 22 },
                    { 9, "Almacenamiento", new DateTime(2025, 10, 14, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6834), "Disco duro portátil USB 3.0 de 1TB para backup y almacenamiento", true, "Disco Duro Externo 1TB", 75.00m, 18 },
                    { 10, "Electrónicos", new DateTime(2025, 10, 16, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6836), "Impresora a color con escáner y Wi-Fi integrado", true, "Impresora Multifuncional", 199.99m, 7 },
                    { 11, "Mobiliario", new DateTime(2025, 10, 18, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6838), "Silla de oficina con soporte lumbar y reposabrazos ajustables", true, "Silla de Oficina Ergonómica", 145.00m, 20 },
                    { 12, "Mobiliario", new DateTime(2025, 10, 20, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6839), "Escritorio ejecutivo de madera maciza con cajones", true, "Escritorio de Madera", 320.00m, 5 },
                    { 13, "Iluminación", new DateTime(2025, 10, 22, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6841), "Lámpara LED regulable con brazo articulado y carga USB", true, "Lámpara LED de Escritorio", 38.50m, 35 },
                    { 14, "Accesorios", new DateTime(2025, 10, 24, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6842), "Kit organizador de cables para escritorio con clips y canaletas", true, "Organizador de Cables", 15.99m, 60 },
                    { 15, "Decoración", new DateTime(2025, 10, 26, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6844), "Planta suculenta en maceta decorativa ideal para oficina", true, "Planta de Escritorio", 12.00m, 40 },
                    { 16, "Gaming", new DateTime(2025, 10, 13, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6845), "Silla gaming ergonómica con iluminación RGB y soporte cervical", true, "Silla Gaming RGB", 299.99m, 8 },
                    { 17, "Gaming", new DateTime(2025, 10, 15, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6847), "Mouse gaming con sensor de alta precisión y 12 botones programables", true, "Mouse Gaming 12000 DPI", 65.00m, 25 },
                    { 18, "Gaming", new DateTime(2025, 10, 17, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6848), "Alfombrilla gaming XXL con iluminación RGB y superficie micro-texturizada", true, "Pad RGB XXL", 32.99m, 30 },
                    { 19, "Accesorios", new DateTime(2025, 10, 19, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6849), "Cable HDMI de alta velocidad compatible con 4K y HDR", true, "Cable HDMI 4K", 18.99m, 3 },
                    { 20, "Accesorios", new DateTime(2025, 10, 21, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6851), "Hub USB-C con múltiples puertos USB, HDMI y carga PD", true, "Adaptador USB-C Hub", 42.00m, 2 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "IsActive", "Name", "Password", "Role" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 9, 28, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6714), "admin@sistema.com", true, "Administrador", "admin123", 1 },
                    { 2, new DateTime(2025, 10, 3, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6719), "juan@email.com", true, "Juan Pérez", "cliente123", 3 },
                    { 3, new DateTime(2025, 10, 8, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6721), "maria@email.com", true, "María García", "empleado123", 2 },
                    { 4, new DateTime(2025, 10, 10, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6722), "carlos@email.com", true, "Carlos López", "cliente123", 3 },
                    { 5, new DateTime(2025, 10, 13, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6724), "ana@email.com", true, "Ana Martínez", "cliente123", 3 },
                    { 6, new DateTime(2025, 10, 16, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6725), "pedro@email.com", true, "Pedro Rodríguez", "empleado123", 2 },
                    { 7, new DateTime(2025, 10, 18, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6727), "laura@email.com", true, "Laura Sánchez", "cliente123", 3 },
                    { 8, new DateTime(2025, 10, 20, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6728), "miguel@email.com", true, "Miguel Torres", "cliente123", 3 }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "CustomerId", "Notes", "OrderDate", "Status", "Total" },
                values: new object[,]
                {
                    { 1, 2, "Entrega en horario de oficina", new DateTime(2025, 10, 13, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6878), 4, 875.99m },
                    { 2, 4, "Cliente satisfecho", new DateTime(2025, 10, 16, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6900), 4, 205.99m },
                    { 3, 5, "Envío express solicitado", new DateTime(2025, 10, 20, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6902), 3, 650.00m },
                    { 4, 7, "Verificar dirección de entrega", new DateTime(2025, 10, 23, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6903), 2, 332.98m },
                    { 5, 8, "Pedido urgente", new DateTime(2025, 10, 25, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6905), 1, 158.49m },
                    { 6, 2, "Regalo para cumpleaños", new DateTime(2025, 10, 27, 23, 40, 54, 117, DateTimeKind.Utc).AddTicks(6907), 1, 89.99m }
                });

            migrationBuilder.InsertData(
                table: "OrderItems",
                columns: new[] { "Id", "OrderId", "ProductId", "Quantity", "Subtotal", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 1, 1, 1, 850.00m, 850.00m },
                    { 2, 1, 2, 1, 25.99m, 25.99m },
                    { 3, 2, 4, 1, 180.00m, 180.00m },
                    { 4, 2, 2, 1, 25.99m, 25.99m },
                    { 5, 3, 5, 1, 650.00m, 650.00m },
                    { 6, 4, 16, 1, 299.99m, 299.99m },
                    { 7, 4, 18, 1, 32.99m, 32.99m },
                    { 8, 5, 6, 1, 120.00m, 120.00m },
                    { 9, 5, 13, 1, 38.49m, 38.49m },
                    { 10, 6, 3, 1, 89.99m, 89.99m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ProductId",
                table: "OrderItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}