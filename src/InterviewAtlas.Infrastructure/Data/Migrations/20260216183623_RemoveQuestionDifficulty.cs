using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InterviewAtlas.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveQuestionDifficulty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Difficulty",
                table: "InterviewQuestions");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Difficulty",
                table: "InterviewQuestions",
                type: "integer",
                nullable: true);
        }
    }
}
