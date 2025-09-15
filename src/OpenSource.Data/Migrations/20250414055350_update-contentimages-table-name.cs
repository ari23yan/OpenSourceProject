using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSource.Data.Migrations
{
    /// <inheritdoc />
    public partial class updatecontentimagestablename : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Content_Image_Contents_ContentId",
                schema: "General",
                table: "Content_Image");

            migrationBuilder.DropForeignKey(
                name: "FK_Content_Image_Images_ImageId",
                schema: "General",
                table: "Content_Image");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Content_Image",
                schema: "General",
                table: "Content_Image");

            migrationBuilder.RenameTable(
                name: "Content_Image",
                schema: "General",
                newName: "Content_Images",
                newSchema: "General");

            migrationBuilder.RenameIndex(
                name: "IX_Content_Image_ImageId",
                schema: "General",
                table: "Content_Images",
                newName: "IX_Content_Images_ImageId");

            migrationBuilder.RenameIndex(
                name: "IX_Content_Image_ContentId",
                schema: "General",
                table: "Content_Images",
                newName: "IX_Content_Images_ContentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Content_Images",
                schema: "General",
                table: "Content_Images",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Content_Images_Contents_ContentId",
                schema: "General",
                table: "Content_Images",
                column: "ContentId",
                principalSchema: "General",
                principalTable: "Contents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Content_Images_Images_ImageId",
                schema: "General",
                table: "Content_Images",
                column: "ImageId",
                principalSchema: "General",
                principalTable: "Images",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Content_Images_Contents_ContentId",
                schema: "General",
                table: "Content_Images");

            migrationBuilder.DropForeignKey(
                name: "FK_Content_Images_Images_ImageId",
                schema: "General",
                table: "Content_Images");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Content_Images",
                schema: "General",
                table: "Content_Images");

            migrationBuilder.RenameTable(
                name: "Content_Images",
                schema: "General",
                newName: "Content_Image",
                newSchema: "General");

            migrationBuilder.RenameIndex(
                name: "IX_Content_Images_ImageId",
                schema: "General",
                table: "Content_Image",
                newName: "IX_Content_Image_ImageId");

            migrationBuilder.RenameIndex(
                name: "IX_Content_Images_ContentId",
                schema: "General",
                table: "Content_Image",
                newName: "IX_Content_Image_ContentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Content_Image",
                schema: "General",
                table: "Content_Image",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Content_Image_Contents_ContentId",
                schema: "General",
                table: "Content_Image",
                column: "ContentId",
                principalSchema: "General",
                principalTable: "Contents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Content_Image_Images_ImageId",
                schema: "General",
                table: "Content_Image",
                column: "ImageId",
                principalSchema: "General",
                principalTable: "Images",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
