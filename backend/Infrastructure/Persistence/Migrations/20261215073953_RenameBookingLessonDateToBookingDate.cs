using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TutoringScheduling.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RenameBookingLessonDateToBookingDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LessonDate",
                table: "Bookings",
                newName: "BookingDate");

            migrationBuilder.RenameIndex(
                name: "IX_Bookings_TutorId_LessonDate",
                table: "Bookings",
                newName: "IX_Bookings_TutorId_BookingDate");

            migrationBuilder.RenameIndex(
                name: "IX_Bookings_RoomId_LessonDate",
                table: "Bookings",
                newName: "IX_Bookings_RoomId_BookingDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "BookingDate",
                table: "Bookings",
                newName: "LessonDate");

            migrationBuilder.RenameIndex(
                name: "IX_Bookings_TutorId_BookingDate",
                table: "Bookings",
                newName: "IX_Bookings_TutorId_LessonDate");

            migrationBuilder.RenameIndex(
                name: "IX_Bookings_RoomId_BookingDate",
                table: "Bookings",
                newName: "IX_Bookings_RoomId_LessonDate");
        }
    }
}
