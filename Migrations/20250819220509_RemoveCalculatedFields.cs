using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TeamShiftScheduler.Migrations
{
    /// <inheritdoc />
    public partial class RemoveCalculatedFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DaysOffAfterShift",
                table: "ShiftTypes");

            migrationBuilder.DropColumn(
                name: "DurationHours",
                table: "ShiftTypes");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DaysOffAfterShift",
                table: "ShiftTypes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "DurationHours",
                table: "ShiftTypes",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }
    }
}
