using CineMixBooking.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineMixBooking.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261215214148_AddActorNews")]
public partial class AddActorNews : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "News",
            table: "Actors",
            type: "nvarchar(2000)",
            maxLength: 2000,
            nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "News",
            table: "Actors");
    }
}