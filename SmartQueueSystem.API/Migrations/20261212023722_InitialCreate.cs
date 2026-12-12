using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SmartQueueSystem.API.Migrations;

/// <inheritdoc />
public partial class _20261212023722_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "organizations",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                name = table.Column<string>(type: "text", nullable: false),
                address = table.Column<string>(type: "text", nullable: true),
                active = table.Column<bool>(type: "boolean", nullable: false),
                qr_token = table.Column<string>(type: "text", nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_organizations", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "services",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                name = table.Column<string>(type: "text", nullable: false),
                description = table.Column<string>(type: "text", nullable: true),
                active = table.Column<bool>(type: "boolean", nullable: false),
                organization_id = table.Column<long>(type: "bigint", nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_services", x => x.id);
                table.ForeignKey(
                    name: "fk_services_organizations_organization_id",
                    column: x => x.organization_id,
                    principalTable: "organizations",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "users",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                name = table.Column<string>(type: "text", nullable: false),
                email = table.Column<string>(type: "text", nullable: false),
                password_hash = table.Column<string>(type: "text", nullable: false),
                role = table.Column<string>(type: "text", nullable: false),
                active = table.Column<bool>(type: "boolean", nullable: false),
                organization_id = table.Column<long>(type: "bigint", nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_users", x => x.id);
                table.ForeignKey(
                    name: "fk_users_organizations_organization_id",
                    column: x => x.organization_id,
                    principalTable: "organizations",
                    principalColumn: "id");
            });

        migrationBuilder.CreateTable(
            name: "counters",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                name = table.Column<string>(type: "text", nullable: false),
                active = table.Column<bool>(type: "boolean", nullable: false),
                service_id = table.Column<long>(type: "bigint", nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_counters", x => x.id);
                table.ForeignKey(
                    name: "fk_counters_services_service_id",
                    column: x => x.service_id,
                    principalTable: "services",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "counter_agents",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                counter_id = table.Column<long>(type: "bigint", nullable: false),
                agent_id = table.Column<long>(type: "bigint", nullable: false),
                assigned_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                unassigned_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_counter_agents", x => x.id);
                table.ForeignKey(
                    name: "fk_counter_agents_counters_counter_id",
                    column: x => x.counter_id,
                    principalTable: "counters",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_counter_agents_users_agent_id",
                    column: x => x.agent_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "tickets",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                number = table.Column<int>(type: "integer", nullable: false),
                status = table.Column<string>(type: "text", nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                called_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                started_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                finished_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                service_id = table.Column<long>(type: "bigint", nullable: false),
                counter_id = table.Column<long>(type: "bigint", nullable: true),
                agent_id = table.Column<long>(type: "bigint", nullable: true),
                ticket_date = table.Column<DateOnly>(type: "date", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_tickets", x => x.id);
                table.ForeignKey(
                    name: "fk_tickets_counters_counter_id",
                    column: x => x.counter_id,
                    principalTable: "counters",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_tickets_services_service_id",
                    column: x => x.service_id,
                    principalTable: "services",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_tickets_users_agent_id",
                    column: x => x.agent_id,
                    principalTable: "users",
                    principalColumn: "id");
            });

        migrationBuilder.CreateIndex(
            name: "ix_counter_agents_agent_id",
            table: "counter_agents",
            column: "agent_id");

        migrationBuilder.CreateIndex(
            name: "ix_counter_agents_counter_id",
            table: "counter_agents",
            column: "counter_id");

        migrationBuilder.CreateIndex(
            name: "ix_counters_service_id_name",
            table: "counters",
            columns: new[] { "service_id", "name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_organizations_qr_token",
            table: "organizations",
            column: "qr_token",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_services_organization_id_name",
            table: "services",
            columns: new[] { "organization_id", "name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_tickets_agent_id",
            table: "tickets",
            column: "agent_id");

        migrationBuilder.CreateIndex(
            name: "ix_tickets_counter_id",
            table: "tickets",
            column: "counter_id");

        migrationBuilder.CreateIndex(
            name: "ix_tickets_service_id_ticket_date_number",
            table: "tickets",
            columns: new[] { "service_id", "ticket_date", "number" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_users_email",
            table: "users",
            column: "email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_users_organization_id",
            table: "users",
            column: "organization_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "counter_agents");

        migrationBuilder.DropTable(
            name: "tickets");

        migrationBuilder.DropTable(
            name: "counters");

        migrationBuilder.DropTable(
            name: "users");

        migrationBuilder.DropTable(
            name: "services");

        migrationBuilder.DropTable(
            name: "organizations");
    }
}
