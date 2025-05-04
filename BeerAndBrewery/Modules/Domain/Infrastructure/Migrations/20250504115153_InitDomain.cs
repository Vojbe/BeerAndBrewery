using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BeerAndBrewery.Modules.Domain.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitDomain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Address",
                columns: table => new
                {
                    AddressId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Street = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Number = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    City = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PostalCode = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Address", x => x.AddressId);
                });

            migrationBuilder.CreateTable(
                name: "Hop",
                columns: table => new
                {
                    HopId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Consistency = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Origin = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hop", x => x.HopId);
                });

            migrationBuilder.CreateTable(
                name: "Package",
                columns: table => new
                {
                    PackageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Material = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Package", x => x.PackageId);
                });

            migrationBuilder.CreateTable(
                name: "Person",
                columns: table => new
                {
                    PersonId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Person", x => x.PersonId);
                });

            migrationBuilder.CreateTable(
                name: "Brewer",
                columns: table => new
                {
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    Experience = table.Column<int>(type: "int", nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Brewer", x => x.PersonId);
                    table.ForeignKey(
                        name: "FK_Brewer_Person_PersonId",
                        column: x => x.PersonId,
                        principalTable: "Person",
                        principalColumn: "PersonId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Owner",
                columns: table => new
                {
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Company = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Owner", x => x.PersonId);
                    table.ForeignKey(
                        name: "FK_Owner_Person_PersonId",
                        column: x => x.PersonId,
                        principalTable: "Person",
                        principalColumn: "PersonId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Brewery",
                columns: table => new
                {
                    BreweryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    AddressId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Contact = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Brewery", x => x.BreweryId);
                    table.ForeignKey(
                        name: "FK_Brewery_Address_AddressId",
                        column: x => x.AddressId,
                        principalTable: "Address",
                        principalColumn: "AddressId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Brewery_Owner_PersonId",
                        column: x => x.PersonId,
                        principalTable: "Owner",
                        principalColumn: "PersonId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Employment",
                columns: table => new
                {
                    EmploymentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    BreweryId = table.Column<int>(type: "int", nullable: false),
                    BeginDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employment", x => new { x.EmploymentId, x.BreweryId, x.PersonId });
                    table.ForeignKey(
                        name: "FK_Employment_Brewer_PersonId",
                        column: x => x.PersonId,
                        principalTable: "Brewer",
                        principalColumn: "PersonId");
                    table.ForeignKey(
                        name: "FK_Employment_Brewery_BreweryId",
                        column: x => x.BreweryId,
                        principalTable: "Brewery",
                        principalColumn: "BreweryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HeadBrewer",
                columns: table => new
                {
                    EmploymentId = table.Column<int>(type: "int", nullable: false),
                    BreweryId = table.Column<int>(type: "int", nullable: false),
                    PersonId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HeadBrewer", x => new { x.EmploymentId, x.BreweryId, x.PersonId });
                    table.ForeignKey(
                        name: "FK_HeadBrewer_Employment_EmploymentId_BreweryId_PersonId",
                        columns: x => new { x.EmploymentId, x.BreweryId, x.PersonId },
                        principalTable: "Employment",
                        principalColumns: new[] { "EmploymentId", "BreweryId", "PersonId" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Beer",
                columns: table => new
                {
                    BeerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BreweryId = table.Column<int>(type: "int", nullable: false),
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    EmploymentId = table.Column<int>(type: "int", nullable: false),
                    BrewerBreweryId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Beer", x => x.BeerId);
                    table.CheckConstraint("chk_brewery_head_brewer", "Beer.BreweryId = Beer.BrewerBreweryId");
                    table.ForeignKey(
                        name: "FK_Beer_Brewery_BreweryId",
                        column: x => x.BreweryId,
                        principalTable: "Brewery",
                        principalColumn: "BreweryId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Beer_HeadBrewer_EmploymentId_BrewerBreweryId_PersonId",
                        columns: x => new { x.EmploymentId, x.BrewerBreweryId, x.PersonId },
                        principalTable: "HeadBrewer",
                        principalColumns: new[] { "EmploymentId", "BreweryId", "PersonId" },
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "BeerType",
                columns: table => new
                {
                    BeerTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BeerId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Degree = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BeerType", x => x.BeerTypeId);
                    table.ForeignKey(
                        name: "FK_BeerType_Beer_BeerId",
                        column: x => x.BeerId,
                        principalTable: "Beer",
                        principalColumn: "BeerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HopType",
                columns: table => new
                {
                    HopId = table.Column<int>(type: "int", nullable: false),
                    BeerTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HopType", x => new { x.HopId, x.BeerTypeId });
                    table.ForeignKey(
                        name: "FK_HopType_BeerType_BeerTypeId",
                        column: x => x.BeerTypeId,
                        principalTable: "BeerType",
                        principalColumn: "BeerTypeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HopType_Hop_HopId",
                        column: x => x.HopId,
                        principalTable: "Hop",
                        principalColumn: "HopId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PackageType",
                columns: table => new
                {
                    PackageId = table.Column<int>(type: "int", nullable: false),
                    BeerTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackageType", x => new { x.PackageId, x.BeerTypeId });
                    table.ForeignKey(
                        name: "FK_PackageType_BeerType_BeerTypeId",
                        column: x => x.BeerTypeId,
                        principalTable: "BeerType",
                        principalColumn: "BeerTypeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PackageType_Package_PackageId",
                        column: x => x.PackageId,
                        principalTable: "Package",
                        principalColumn: "PackageId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Beer_BreweryId",
                table: "Beer",
                column: "BreweryId");

            migrationBuilder.CreateIndex(
                name: "IX_Beer_EmploymentId_BrewerBreweryId_PersonId",
                table: "Beer",
                columns: new[] { "EmploymentId", "BrewerBreweryId", "PersonId" });

            migrationBuilder.CreateIndex(
                name: "IX_BeerType_BeerId",
                table: "BeerType",
                column: "BeerId");

            migrationBuilder.CreateIndex(
                name: "IX_Brewery_AddressId",
                table: "Brewery",
                column: "AddressId");

            migrationBuilder.CreateIndex(
                name: "IX_Brewery_PersonId",
                table: "Brewery",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_Employment_BreweryId",
                table: "Employment",
                column: "BreweryId");

            migrationBuilder.CreateIndex(
                name: "IX_Employment_PersonId",
                table: "Employment",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_HeadBrewer_EmploymentId_BreweryId_PersonId",
                table: "HeadBrewer",
                columns: new[] { "EmploymentId", "BreweryId", "PersonId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HopType_BeerTypeId",
                table: "HopType",
                column: "BeerTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PackageType_BeerTypeId",
                table: "PackageType",
                column: "BeerTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HopType");

            migrationBuilder.DropTable(
                name: "PackageType");

            migrationBuilder.DropTable(
                name: "Hop");

            migrationBuilder.DropTable(
                name: "BeerType");

            migrationBuilder.DropTable(
                name: "Package");

            migrationBuilder.DropTable(
                name: "Beer");

            migrationBuilder.DropTable(
                name: "HeadBrewer");

            migrationBuilder.DropTable(
                name: "Employment");

            migrationBuilder.DropTable(
                name: "Brewer");

            migrationBuilder.DropTable(
                name: "Brewery");

            migrationBuilder.DropTable(
                name: "Address");

            migrationBuilder.DropTable(
                name: "Owner");

            migrationBuilder.DropTable(
                name: "Person");
        }
    }
}
