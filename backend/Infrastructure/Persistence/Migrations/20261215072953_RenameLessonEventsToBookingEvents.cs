using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TutoringScheduling.Infrastructure.Persistence.Migrations
{
    /// <summary>
    /// Renames LessonEvents to BookingEvents in place. Hand-written: EF scaffolded a
    /// drop-and-create, which would have deleted every recorded event.
    /// </summary>
    public partial class RenameLessonEventsToBookingEvents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LessonEvents_Bookings_LessonId",
                table: "LessonEvents");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LessonEvents",
                table: "LessonEvents");

            migrationBuilder.RenameTable(
                name: "LessonEvents",
                newName: "BookingEvents");

            migrationBuilder.RenameColumn(
                name: "LessonId",
                table: "BookingEvents",
                newName: "BookingId");

            migrationBuilder.RenameIndex(
                name: "IX_LessonEvents_LessonId",
                table: "BookingEvents",
                newName: "IX_BookingEvents_BookingId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BookingEvents",
                table: "BookingEvents",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BookingEvents_Bookings_BookingId",
                table: "BookingEvents",
                column: "BookingId",
                principalTable: "Bookings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookingEvents_Bookings_BookingId",
                table: "BookingEvents");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BookingEvents",
                table: "BookingEvents");

            migrationBuilder.RenameTable(
                name: "BookingEvents",
                newName: "LessonEvents");

            migrationBuilder.RenameColumn(
                name: "BookingId",
                table: "LessonEvents",
                newName: "LessonId");

            migrationBuilder.RenameIndex(
                name: "IX_BookingEvents_BookingId",
                table: "LessonEvents",
                newName: "IX_LessonEvents_LessonId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LessonEvents",
                table: "LessonEvents",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LessonEvents_Bookings_LessonId",
                table: "LessonEvents",
                column: "LessonId",
                principalTable: "Bookings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
