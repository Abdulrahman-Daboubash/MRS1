using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class finallUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Requests_TechnicianCategories_TechnicianCategoryId",
                table: "Requests");

            migrationBuilder.DropIndex(
                name: "IX_Requests_TechnicianCategoryId",
                table: "Requests");

            migrationBuilder.DropColumn(
                name: "TechnicianCategoryId",
                table: "Requests");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "TechnicianCategoryId",
                table: "Requests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Requests_TechnicianCategoryId",
                table: "Requests",
                column: "TechnicianCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Requests_TechnicianCategories_TechnicianCategoryId",
                table: "Requests",
                column: "TechnicianCategoryId",
                principalTable: "TechnicianCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
