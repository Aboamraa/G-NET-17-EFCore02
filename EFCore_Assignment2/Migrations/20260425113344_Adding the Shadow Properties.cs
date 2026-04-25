using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFCore_Assignment2.Migrations
{
    /// <inheritdoc />
    public partial class AddingtheShadowProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EventsAttendees_Attendees_AttendeeId",
                table: "EventsAttendees");

            migrationBuilder.DropForeignKey(
                name: "FK_EventsAttendees_Events_EventId",
                table: "EventsAttendees");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EventsAttendees",
                table: "EventsAttendees");

            migrationBuilder.RenameTable(
                name: "EventsAttendees",
                newName: "GetEventsAttendees");

            migrationBuilder.RenameIndex(
                name: "IX_EventsAttendees_AttendeeId",
                table: "GetEventsAttendees",
                newName: "IX_GetEventsAttendees_AttendeeId");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Events",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Events",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "IssuedDate",
                table: "GetEventsAttendees",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GetEventsAttendees",
                table: "GetEventsAttendees",
                columns: new[] { "EventId", "AttendeeId" });

            migrationBuilder.AddForeignKey(
                name: "FK_GetEventsAttendees_Attendees_AttendeeId",
                table: "GetEventsAttendees",
                column: "AttendeeId",
                principalTable: "Attendees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_GetEventsAttendees_Events_EventId",
                table: "GetEventsAttendees",
                column: "EventId",
                principalTable: "Events",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GetEventsAttendees_Attendees_AttendeeId",
                table: "GetEventsAttendees");

            migrationBuilder.DropForeignKey(
                name: "FK_GetEventsAttendees_Events_EventId",
                table: "GetEventsAttendees");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GetEventsAttendees",
                table: "GetEventsAttendees");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Events");

            migrationBuilder.RenameTable(
                name: "GetEventsAttendees",
                newName: "EventsAttendees");

            migrationBuilder.RenameIndex(
                name: "IX_GetEventsAttendees_AttendeeId",
                table: "EventsAttendees",
                newName: "IX_EventsAttendees_AttendeeId");

            migrationBuilder.AlterColumn<DateTime>(
                name: "IssuedDate",
                table: "EventsAttendees",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EventsAttendees",
                table: "EventsAttendees",
                columns: new[] { "EventId", "AttendeeId" });

            migrationBuilder.AddForeignKey(
                name: "FK_EventsAttendees_Attendees_AttendeeId",
                table: "EventsAttendees",
                column: "AttendeeId",
                principalTable: "Attendees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EventsAttendees_Events_EventId",
                table: "EventsAttendees",
                column: "EventId",
                principalTable: "Events",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
