using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vettly.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAzureBlobUploadSupport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BlobName",
                table: "Attachments",
                type: "nvarchar(max)",
                nullable: true);

            // Default existing rows to Uploaded (1): their bytes were already persisted synchronously
            // by the legacy Database/MinIO flow, so they are not pending an Azure SAS upload.
            migrationBuilder.AddColumn<int>(
                name: "UploadStatus",
                table: "Attachments",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<DateTime>(
                name: "UploadedAt",
                table: "Attachments",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BlobName",
                table: "Attachments");

            migrationBuilder.DropColumn(
                name: "UploadStatus",
                table: "Attachments");

            migrationBuilder.DropColumn(
                name: "UploadedAt",
                table: "Attachments");
        }
    }
}
