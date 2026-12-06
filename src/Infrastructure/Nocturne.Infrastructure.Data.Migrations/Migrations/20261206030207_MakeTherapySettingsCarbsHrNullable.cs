using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nocturne.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class MakeTherapySettingsCarbsHrNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "carbs_hr",
                table: "therapy_settings",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // The migrator cannot bypass RLS. Backfill each tenant's newly nullable rows
            // before restoring the old NOT NULL schema; zero is only the rollback value.
            migrationBuilder.Sql("""
                DO $$
                DECLARE
                    tenant RECORD;
                BEGIN
                    FOR tenant IN SELECT id FROM tenants LOOP
                        PERFORM set_config('app.current_tenant_id', tenant.id::text, true);
                        UPDATE therapy_settings SET carbs_hr = 0
                        WHERE tenant_id = tenant.id AND carbs_hr IS NULL;
                    END LOOP;
                END $$;
                """);

            migrationBuilder.AlterColumn<int>(
                name: "carbs_hr",
                table: "therapy_settings",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);
        }
    }
}
