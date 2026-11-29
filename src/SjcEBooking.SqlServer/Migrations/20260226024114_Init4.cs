using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "ttl_transaction_lines",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldDefaultValueSql: "NEWID()");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "tth_transaction_header",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldDefaultValueSql: "NEWID()");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "sys_user",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldDefaultValueSql: "NEWID()");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "sys_dept",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldDefaultValueSql: "NEWID()");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "sys_company",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldDefaultValueSql: "NEWID()");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "sys_branch",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldDefaultValueSql: "NEWID()");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "shp_shipment",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldDefaultValueSql: "NEWID()");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "service_level",
                type: "nvarchar(max)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldDefaultValueSql: "NEWID()");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "rl_port_code",
                type: "nvarchar(max)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldDefaultValueSql: "NEWID()");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "package_type",
                type: "nvarchar(max)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldDefaultValueSql: "NEWID()");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "pac_job_packing",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldDefaultValueSql: "NEWID()");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "org_header",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldDefaultValueSql: "NEWID()");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "org_detail",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldDefaultValueSql: "NEWID()");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "org_contact",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldDefaultValueSql: "NEWID()");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "org_address",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldDefaultValueSql: "NEWID()");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "job_job",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldDefaultValueSql: "NEWID()");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "jch_job_charge",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldDefaultValueSql: "NEWID()");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "currency",
                type: "nvarchar(max)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldDefaultValueSql: "NEWID()");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "ctr_container",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldDefaultValueSql: "NEWID()");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "con_consol",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldDefaultValueSql: "NEWID()");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "add_job_address",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldDefaultValueSql: "NEWID()");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "pk",
                table: "ttl_transaction_lines",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<Guid>(
                name: "pk",
                table: "tth_transaction_header",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<Guid>(
                name: "pk",
                table: "sys_user",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<Guid>(
                name: "pk",
                table: "sys_dept",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<Guid>(
                name: "pk",
                table: "sys_company",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<Guid>(
                name: "pk",
                table: "sys_branch",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<Guid>(
                name: "pk",
                table: "shp_shipment",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<Guid>(
                name: "pk",
                table: "service_level",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<Guid>(
                name: "pk",
                table: "rl_port_code",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<Guid>(
                name: "pk",
                table: "package_type",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<Guid>(
                name: "pk",
                table: "pac_job_packing",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<Guid>(
                name: "pk",
                table: "org_header",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<Guid>(
                name: "pk",
                table: "org_detail",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<Guid>(
                name: "pk",
                table: "org_contact",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<Guid>(
                name: "pk",
                table: "org_address",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<Guid>(
                name: "pk",
                table: "job_job",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<Guid>(
                name: "pk",
                table: "jch_job_charge",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<Guid>(
                name: "pk",
                table: "currency",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<Guid>(
                name: "pk",
                table: "ctr_container",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<Guid>(
                name: "pk",
                table: "con_consol",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<Guid>(
                name: "pk",
                table: "add_job_address",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");
        }
    }
}
