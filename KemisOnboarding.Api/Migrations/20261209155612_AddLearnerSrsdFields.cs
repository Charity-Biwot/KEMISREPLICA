using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KemisOnboarding.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddLearnerSrsdFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BirthCertificateDocumentPath",
                table: "Learners",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BirthCertificateNumber",
                table: "Learners",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CitizenshipStatus",
                table: "Learners",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CountyOfBirth",
                table: "Learners",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FatherFullName",
                table: "Learners",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FatherIdDocumentPath",
                table: "Learners",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FatherPhoneNumber",
                table: "Learners",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GuardianFullName",
                table: "Learners",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GuardianIdNumber",
                table: "Learners",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GuardianPhoneNumber",
                table: "Learners",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasSpecialNeeds",
                table: "Learners",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsOrphan",
                table: "Learners",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KnecAssessmentNumber",
                table: "Learners",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationOfBirth",
                table: "Learners",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherFullName",
                table: "Learners",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherIdDocumentPath",
                table: "Learners",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherPhoneNumber",
                table: "Learners",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PassportPhotoPath",
                table: "Learners",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialNeedsType",
                table: "Learners",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SubCountyOfBirth",
                table: "Learners",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BirthCertificateDocumentPath",
                table: "Learners");

            migrationBuilder.DropColumn(
                name: "BirthCertificateNumber",
                table: "Learners");

            migrationBuilder.DropColumn(
                name: "CitizenshipStatus",
                table: "Learners");

            migrationBuilder.DropColumn(
                name: "CountyOfBirth",
                table: "Learners");

            migrationBuilder.DropColumn(
                name: "FatherFullName",
                table: "Learners");

            migrationBuilder.DropColumn(
                name: "FatherIdDocumentPath",
                table: "Learners");

            migrationBuilder.DropColumn(
                name: "FatherPhoneNumber",
                table: "Learners");

            migrationBuilder.DropColumn(
                name: "GuardianFullName",
                table: "Learners");

            migrationBuilder.DropColumn(
                name: "GuardianIdNumber",
                table: "Learners");

            migrationBuilder.DropColumn(
                name: "GuardianPhoneNumber",
                table: "Learners");

            migrationBuilder.DropColumn(
                name: "HasSpecialNeeds",
                table: "Learners");

            migrationBuilder.DropColumn(
                name: "IsOrphan",
                table: "Learners");

            migrationBuilder.DropColumn(
                name: "KnecAssessmentNumber",
                table: "Learners");

            migrationBuilder.DropColumn(
                name: "LocationOfBirth",
                table: "Learners");

            migrationBuilder.DropColumn(
                name: "MotherFullName",
                table: "Learners");

            migrationBuilder.DropColumn(
                name: "MotherIdDocumentPath",
                table: "Learners");

            migrationBuilder.DropColumn(
                name: "MotherPhoneNumber",
                table: "Learners");

            migrationBuilder.DropColumn(
                name: "PassportPhotoPath",
                table: "Learners");

            migrationBuilder.DropColumn(
                name: "SpecialNeedsType",
                table: "Learners");

            migrationBuilder.DropColumn(
                name: "SubCountyOfBirth",
                table: "Learners");
        }
    }
}
