using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MVC_GYM_WEB.Migrations
{
    /// <inheritdoc />
    public partial class fixemail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "Ch-Email1",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "Ch-Phone1",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "Ch-Email",
                table: "Members");

            migrationBuilder.DropCheckConstraint(
                name: "Ch-Phone",
                table: "Members");

            migrationBuilder.AddCheckConstraint(
                name: "Ch-Email1",
                table: "Trainers",
                sql: "[Email] LIKE '_%@_%._%'");

            migrationBuilder.AddCheckConstraint(
                name: "Ch-Phone1",
                table: "Trainers",
                sql: "[Phone] LIKE '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");

            migrationBuilder.AddCheckConstraint(
                name: "Ch-Email",
                table: "Members",
                sql: "[Email] LIKE '_%@_%._%'");

            migrationBuilder.AddCheckConstraint(
                name: "Ch-Phone",
                table: "Members",
                sql: "[Phone] LIKE '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "Ch-Email1",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "Ch-Phone1",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "Ch-Email",
                table: "Members");

            migrationBuilder.DropCheckConstraint(
                name: "Ch-Phone",
                table: "Members");

            migrationBuilder.AddCheckConstraint(
                name: "Ch-Email1",
                table: "Trainers",
                sql: "[Email] Like '_%@_%.'");

            migrationBuilder.AddCheckConstraint(
                name: "Ch-Phone1",
                table: "Trainers",
                sql: "[Phone] Like '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");

            migrationBuilder.AddCheckConstraint(
                name: "Ch-Email",
                table: "Members",
                sql: "[Email] Like '_%@_%.'");

            migrationBuilder.AddCheckConstraint(
                name: "Ch-Phone",
                table: "Members",
                sql: "[Phone] Like '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");
        }
    }
}
