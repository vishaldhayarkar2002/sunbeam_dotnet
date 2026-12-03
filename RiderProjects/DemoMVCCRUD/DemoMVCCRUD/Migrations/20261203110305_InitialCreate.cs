using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DemoMVCCRUD.Migrations;

/// <inheritdoc />
public partial class _20261203110305_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Employee",
            columns: table => new
            {
                No = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                Address = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Employee", x => x.No);
            });

        migrationBuilder.CreateTable(
            name: "Subject",
            columns: table => new
            {
                SubjectID = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                SubjectName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Subject", x => x.SubjectID);
            });

        migrationBuilder.CreateTable(
            name: "Trainer",
            columns: table => new
            {
                TrainerID = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                TrainerName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Trainer", x => x.TrainerID);
            });

        migrationBuilder.CreateTable(
            name: "SubjectTrainer",
            columns: table => new
            {
                SubjectsSubjectID = table.Column<int>(type: "INTEGER", nullable: false),
                TrainersTrainerID = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SubjectTrainer", x => new { x.SubjectsSubjectID, x.TrainersTrainerID });
                table.ForeignKey(
                    name: "FK_SubjectTrainer_Subject_SubjectsSubjectID",
                    column: x => x.SubjectsSubjectID,
                    principalTable: "Subject",
                    principalColumn: "SubjectID",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_SubjectTrainer_Trainer_TrainersTrainerID",
                    column: x => x.TrainersTrainerID,
                    principalTable: "Trainer",
                    principalColumn: "TrainerID",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_SubjectTrainer_TrainersTrainerID",
            table: "SubjectTrainer",
            column: "TrainersTrainerID");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Employee");

        migrationBuilder.DropTable(
            name: "SubjectTrainer");

        migrationBuilder.DropTable(
            name: "Subject");

        migrationBuilder.DropTable(
            name: "Trainer");
    }
}
