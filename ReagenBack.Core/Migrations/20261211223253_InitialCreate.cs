using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ReagenBack.Core.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "control_agencies",
                columns: table => new
                {
                    id = table
                        .Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_control_agencies", x => x.id);
                }
            );

            migrationBuilder.CreateTable(
                name: "funding_sources",
                columns: table => new
                {
                    id = table
                        .Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_funding_sources", x => x.id);
                }
            );

            migrationBuilder.CreateTable(
                name: "laboratories",
                columns: table => new
                {
                    id = table
                        .Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_laboratories", x => x.id);
                }
            );

            migrationBuilder.CreateTable(
                name: "suppliers",
                columns: table => new
                {
                    id = table
                        .Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_suppliers", x => x.id);
                }
            );

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table
                        .Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    auth_provider_id = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: true),
                    email = table.Column<string>(type: "text", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_users", x => x.id);
                }
            );

            migrationBuilder.CreateTable(
                name: "reagents",
                columns: table => new
                {
                    id = table
                        .Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    dimension = table.Column<int>(type: "integer", nullable: false),
                    control_agency_id = table.Column<int>(type: "integer", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_reagents", x => x.id);
                    table.ForeignKey(
                        name: "fk_reagents_control_agencies_control_agency_id",
                        column: x => x.control_agency_id,
                        principalTable: "control_agencies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "sizes",
                columns: table => new
                {
                    id = table
                        .Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    amount = table.Column<double>(type: "double precision", nullable: false),
                    unit = table.Column<string>(
                        type: "character varying(20)",
                        maxLength: 20,
                        nullable: false
                    ),
                    reagent_id = table.Column<int>(type: "integer", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sizes", x => x.id);
                    table.ForeignKey(
                        name: "fk_sizes_reagents_reagent_id",
                        column: x => x.reagent_id,
                        principalTable: "reagents",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "packages",
                columns: table => new
                {
                    id = table
                        .Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    purity = table.Column<double>(type: "double precision", nullable: false),
                    in_date = table.Column<DateOnly>(type: "date", nullable: false),
                    expire_date = table.Column<DateOnly>(type: "date", nullable: false),
                    size_id = table.Column<int>(type: "integer", nullable: false),
                    reagent_id = table.Column<int>(type: "integer", nullable: false),
                    funding_source_id = table.Column<int>(type: "integer", nullable: true),
                    supplier_id = table.Column<int>(type: "integer", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_packages", x => x.id);
                    table.ForeignKey(
                        name: "fk_packages_funding_sources_funding_source_id",
                        column: x => x.funding_source_id,
                        principalTable: "funding_sources",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull
                    );
                    table.ForeignKey(
                        name: "fk_packages_reagents_reagent_id",
                        column: x => x.reagent_id,
                        principalTable: "reagents",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "fk_packages_sizes_size_id",
                        column: x => x.size_id,
                        principalTable: "sizes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "fk_packages_suppliers_supplier_id",
                        column: x => x.supplier_id,
                        principalTable: "suppliers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "vials",
                columns: table => new
                {
                    id = table
                        .Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    out_date = table.Column<DateOnly>(type: "date", nullable: true),
                    package_id = table.Column<int>(type: "integer", nullable: false),
                    laboratory_id = table.Column<int>(type: "integer", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_vials", x => x.id);
                    table.ForeignKey(
                        name: "fk_vials_laboratories_laboratory_id",
                        column: x => x.laboratory_id,
                        principalTable: "laboratories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "fk_vials_packages_package_id",
                        column: x => x.package_id,
                        principalTable: "packages",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "ix_control_agencies_user_id_name",
                table: "control_agencies",
                columns: new[] { "user_id", "name" },
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "ix_funding_sources_user_id_name",
                table: "funding_sources",
                columns: new[] { "user_id", "name" },
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "ix_laboratories_user_id_name",
                table: "laboratories",
                columns: new[] { "user_id", "name" },
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "ix_packages_funding_source_id",
                table: "packages",
                column: "funding_source_id"
            );

            migrationBuilder.CreateIndex(
                name: "ix_packages_reagent_id",
                table: "packages",
                column: "reagent_id"
            );

            migrationBuilder.CreateIndex(
                name: "ix_packages_size_id",
                table: "packages",
                column: "size_id"
            );

            migrationBuilder.CreateIndex(
                name: "ix_packages_supplier_id",
                table: "packages",
                column: "supplier_id"
            );

            migrationBuilder.CreateIndex(
                name: "ix_reagents_control_agency_id",
                table: "reagents",
                column: "control_agency_id"
            );

            migrationBuilder.CreateIndex(
                name: "ix_sizes_reagent_id",
                table: "sizes",
                column: "reagent_id"
            );

            migrationBuilder.CreateIndex(
                name: "ix_suppliers_user_id_name",
                table: "suppliers",
                columns: new[] { "user_id", "name" },
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "ix_vials_laboratory_id",
                table: "vials",
                column: "laboratory_id"
            );

            migrationBuilder.CreateIndex(
                name: "ix_vials_package_id",
                table: "vials",
                column: "package_id"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "users");

            migrationBuilder.DropTable(name: "vials");

            migrationBuilder.DropTable(name: "laboratories");

            migrationBuilder.DropTable(name: "packages");

            migrationBuilder.DropTable(name: "funding_sources");

            migrationBuilder.DropTable(name: "sizes");

            migrationBuilder.DropTable(name: "suppliers");

            migrationBuilder.DropTable(name: "reagents");

            migrationBuilder.DropTable(name: "control_agencies");
        }
    }
}
