using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Oracle.EntityFrameworkCore.Metadata;

namespace EmployeeManagementSystem.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DESIGNATIONS",
                columns: table => new
                {
                    DESIG_ID = table.Column<int>(nullable: false)
                        .Annotation("Oracle:ValueGenerationStrategy", OracleValueGenerationStrategy.IdentityColumn),
                    DESIG_NAME = table.Column<string>(maxLength: 150, nullable: false),
                    DEPT_ID = table.Column<int>(nullable: false),
                    CREATED_AT = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DESIGNATIONS", x => x.DESIG_ID);
                });

            migrationBuilder.CreateTable(
                name: "EMPLOYEES",
                columns: table => new
                {
                    EMP_ID = table.Column<int>(nullable: false)
                        .Annotation("Oracle:ValueGenerationStrategy", OracleValueGenerationStrategy.IdentityColumn),
                    FIRST_NAME = table.Column<string>(maxLength: 100, nullable: false),
                    LAST_NAME = table.Column<string>(maxLength: 100, nullable: false),
                    EMAIL = table.Column<string>(maxLength: 150, nullable: false),
                    PHONE = table.Column<string>(maxLength: 15, nullable: false),
                    DATE_OF_BIRTH = table.Column<DateTime>(nullable: false),
                    DATE_OF_JOINING = table.Column<DateTime>(nullable: false),
                    GENDER = table.Column<string>(maxLength: 10, nullable: false),
                    ADDRESS = table.Column<string>(maxLength: 500, nullable: true),
                    DEPT_ID = table.Column<int>(nullable: false),
                    DESIG_ID = table.Column<int>(nullable: false),
                    SALARY = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    STATUS = table.Column<string>(maxLength: 20, nullable: false),
                    CREATED_AT = table.Column<DateTime>(nullable: false),
                    UPDATED_AT = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EMPLOYEES", x => x.EMP_ID);
                    table.ForeignKey(
                        name: "FK_EMPLOYEES_DESIGNATIONS_DESIG_ID",
                        column: x => x.DESIG_ID,
                        principalTable: "DESIGNATIONS",
                        principalColumn: "DESIG_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ATTENDANCE",
                columns: table => new
                {
                    ATTENDANCE_ID = table.Column<int>(nullable: false)
                        .Annotation("Oracle:ValueGenerationStrategy", OracleValueGenerationStrategy.IdentityColumn),
                    EMP_ID = table.Column<int>(nullable: false),
                    ATTENDANCE_DATE = table.Column<DateTime>(nullable: false),
                    CHECK_IN = table.Column<DateTime>(nullable: true),
                    CHECK_OUT = table.Column<DateTime>(nullable: true),
                    STATUS = table.Column<string>(maxLength: 20, nullable: false),
                    REMARKS = table.Column<string>(maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ATTENDANCE", x => x.ATTENDANCE_ID);
                    table.ForeignKey(
                        name: "FK_ATTENDANCE_EMPLOYEES_EMP_ID",
                        column: x => x.EMP_ID,
                        principalTable: "EMPLOYEES",
                        principalColumn: "EMP_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DEPARTMENTS",
                columns: table => new
                {
                    DEPT_ID = table.Column<int>(nullable: false)
                        .Annotation("Oracle:ValueGenerationStrategy", OracleValueGenerationStrategy.IdentityColumn),
                    DEPT_NAME = table.Column<string>(maxLength: 150, nullable: false),
                    DEPT_HEAD = table.Column<int>(nullable: true),
                    CREATED_AT = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DEPARTMENTS", x => x.DEPT_ID);
                    table.ForeignKey(
                        name: "FK_DEPARTMENTS_EMPLOYEES_DEPT_HEAD",
                        column: x => x.DEPT_HEAD,
                        principalTable: "EMPLOYEES",
                        principalColumn: "EMP_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LEAVE_REQUESTS",
                columns: table => new
                {
                    LEAVE_ID = table.Column<int>(nullable: false)
                        .Annotation("Oracle:ValueGenerationStrategy", OracleValueGenerationStrategy.IdentityColumn),
                    EMP_ID = table.Column<int>(nullable: false),
                    LEAVE_TYPE = table.Column<string>(maxLength: 50, nullable: false),
                    FROM_DATE = table.Column<DateTime>(nullable: false),
                    TO_DATE = table.Column<DateTime>(nullable: false),
                    TOTAL_DAYS = table.Column<int>(nullable: false),
                    REASON = table.Column<string>(maxLength: 500, nullable: false),
                    STATUS = table.Column<string>(maxLength: 20, nullable: false),
                    APPROVED_BY = table.Column<int>(nullable: true),
                    APPLIED_ON = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LEAVE_REQUESTS", x => x.LEAVE_ID);
                    table.ForeignKey(
                        name: "FK_LEAVE_REQUESTS_EMPLOYEES_APPROVED_BY",
                        column: x => x.APPROVED_BY,
                        principalTable: "EMPLOYEES",
                        principalColumn: "EMP_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LEAVE_REQUESTS_EMPLOYEES_EMP_ID",
                        column: x => x.EMP_ID,
                        principalTable: "EMPLOYEES",
                        principalColumn: "EMP_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "USERS",
                columns: table => new
                {
                    USER_ID = table.Column<int>(nullable: false)
                        .Annotation("Oracle:ValueGenerationStrategy", OracleValueGenerationStrategy.IdentityColumn),
                    EMP_ID = table.Column<int>(nullable: false),
                    USERNAME = table.Column<string>(maxLength: 100, nullable: false),
                    PASSWORD_HASH = table.Column<string>(maxLength: 256, nullable: false),
                    ROLE = table.Column<string>(maxLength: 50, nullable: false),
                    IS_ACTIVE = table.Column<bool>(nullable: false),
                    LAST_LOGIN = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_USERS", x => x.USER_ID);
                    table.ForeignKey(
                        name: "FK_USERS_EMPLOYEES_EMP_ID",
                        column: x => x.EMP_ID,
                        principalTable: "EMPLOYEES",
                        principalColumn: "EMP_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ATTENDANCE_EMP_ID",
                table: "ATTENDANCE",
                column: "EMP_ID");

            migrationBuilder.CreateIndex(
                name: "IX_DEPARTMENTS_DEPT_HEAD",
                table: "DEPARTMENTS",
                column: "DEPT_HEAD");

            migrationBuilder.CreateIndex(
                name: "IX_DEPARTMENTS_DEPT_NAME",
                table: "DEPARTMENTS",
                column: "DEPT_NAME",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DESIGNATIONS_DEPT_ID",
                table: "DESIGNATIONS",
                column: "DEPT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_DESIGNATIONS_DESIG_NAME",
                table: "DESIGNATIONS",
                column: "DESIG_NAME",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EMPLOYEES_DEPT_ID",
                table: "EMPLOYEES",
                column: "DEPT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_EMPLOYEES_DESIG_ID",
                table: "EMPLOYEES",
                column: "DESIG_ID");

            migrationBuilder.CreateIndex(
                name: "IX_EMPLOYEES_EMAIL",
                table: "EMPLOYEES",
                column: "EMAIL",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LEAVE_REQUESTS_APPROVED_BY",
                table: "LEAVE_REQUESTS",
                column: "APPROVED_BY");

            migrationBuilder.CreateIndex(
                name: "IX_LEAVE_REQUESTS_EMP_ID",
                table: "LEAVE_REQUESTS",
                column: "EMP_ID");

            migrationBuilder.CreateIndex(
                name: "IX_USERS_EMP_ID",
                table: "USERS",
                column: "EMP_ID");

            migrationBuilder.CreateIndex(
                name: "IX_USERS_USERNAME",
                table: "USERS",
                column: "USERNAME",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_DESIGNATIONS_DEPARTMENTS_DEPT_ID",
                table: "DESIGNATIONS",
                column: "DEPT_ID",
                principalTable: "DEPARTMENTS",
                principalColumn: "DEPT_ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EMPLOYEES_DEPARTMENTS_DEPT_ID",
                table: "EMPLOYEES",
                column: "DEPT_ID",
                principalTable: "DEPARTMENTS",
                principalColumn: "DEPT_ID",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DEPARTMENTS_EMPLOYEES_DEPT_HEAD",
                table: "DEPARTMENTS");

            migrationBuilder.DropTable(
                name: "ATTENDANCE");

            migrationBuilder.DropTable(
                name: "LEAVE_REQUESTS");

            migrationBuilder.DropTable(
                name: "USERS");

            migrationBuilder.DropTable(
                name: "EMPLOYEES");

            migrationBuilder.DropTable(
                name: "DESIGNATIONS");

            migrationBuilder.DropTable(
                name: "DEPARTMENTS");
        }
    }
}
