using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace unusual_backend.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddStudyRecordCreatedAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "created_at",
                table: "study_records",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            // Backfill existing records: set created_at = last_studied_at
            migrationBuilder.Sql("UPDATE study_records SET created_at = last_studied_at WHERE created_at = '0001-01-01 00:00:00+00';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "created_at",
                table: "study_records");
        }
    }
}
