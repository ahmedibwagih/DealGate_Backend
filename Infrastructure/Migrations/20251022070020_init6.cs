using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class init6 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WF_CONFIGRATIONPROCESSSTEPS",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Process_Id = table.Column<long>(type: "bigint", nullable: true),
                    StepNo = table.Column<int>(type: "int", nullable: true),
                    Action1 = table.Column<string>(name: "Action#1", type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    Action2 = table.Column<string>(name: "Action#2", type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    Action3 = table.Column<string>(name: "Action#3", type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    Action4 = table.Column<string>(name: "Action#4", type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    Action5 = table.Column<string>(name: "Action#5", type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    Action6 = table.Column<string>(name: "Action#6", type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    NextStep1 = table.Column<string>(name: "NextStep#1", type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    NextStep2 = table.Column<string>(name: "NextStep#2", type: "nchar(10)", fixedLength: true, maxLength: 10, nullable: true),
                    NextStep3 = table.Column<string>(name: "NextStep#3", type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    NextStep4 = table.Column<string>(name: "NextStep#4", type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    NextStep5 = table.Column<string>(name: "NextStep#5", type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    NextStep6 = table.Column<string>(name: "NextStep#6", type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    Group_Id = table.Column<long>(type: "bigint", nullable: true),
                    IntegrationStatus_Id = table.Column<long>(type: "bigint", nullable: true),
                    IntegrationUrl = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    IntegrationPostUrl1 = table.Column<string>(name: "IntegrationPostUrl#1", type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
                    IntegrationPostUrl2 = table.Column<string>(name: "IntegrationPostUrl#2", type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
                    IntegrationPostUrl3 = table.Column<string>(name: "IntegrationPostUrl#3", type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
                    IntegrationPostUrl4 = table.Column<string>(name: "IntegrationPostUrl#4", type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
                    IntegrationPostUrl5 = table.Column<string>(name: "IntegrationPostUrl#5", type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
                    IntegrationPostUrl6 = table.Column<string>(name: "IntegrationPostUrl#6", type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
                    StepType_Id = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBL_CONFIGRATIONPROCESSSTEPS", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WF_GROUPS",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupName = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    Sys_Id = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBL_GROUPS", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WF_INTEGRATIONSTATUS",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBL_INTEGRATION_STATUS", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WF_INTEGRATIONSYSTEMS",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IntegrationSystemName = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: true),
                    Description = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBL_INTEGRATIONSYSTEMS", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WF_PROCESSES",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProcessName = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
                    Description = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
                    Design_Json = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    Sys_Id = table.Column<long>(type: "bigint", nullable: true),
                    ProcessDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    ProcessType_Id = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBL_PROCESSES", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WF_PROCESSINSTANCE",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Process_Id = table.Column<long>(type: "bigint", nullable: true),
                    User_Id = table.Column<long>(type: "bigint", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    KeyValues = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBL_PROCESSINSTANCE", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WF_PROCESSINSTANCESTEPS",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProcessInstance_Id = table.Column<long>(type: "bigint", nullable: true),
                    User_Id = table.Column<long>(type: "bigint", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RequiredKeyValues = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    Action = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    IsFinished = table.Column<bool>(type: "bit", nullable: true),
                    ConfigProcStep_Id = table.Column<long>(type: "bigint", nullable: true),
                    DesignLocation = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBL_PROCESSINSTANCESTEPS", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WF_PROCESSTYPES",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProcessTypeName = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBL_PROCESSTYPES", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WF_STEPPROPERTIESVALUES",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProcInstanceStep_Id = table.Column<long>(type: "bigint", nullable: true),
                    StepTypeProp_Id = table.Column<long>(type: "bigint", nullable: true),
                    Value = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBL_STEPPROPERTIESVALUES", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WF_STEPTYPEPROPERTIES",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StepType_Id = table.Column<long>(type: "bigint", nullable: true),
                    StepTypePropName = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
                    StepTypePropType = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    IntegrationUrl = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBL_STEPTYPEPROPERTIES", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WF_STEPTYPES",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StepName = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBL_STEPTYPES", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WF_USERGROUPS",
                columns: table => new
                {
                    User_Id = table.Column<long>(type: "bigint", nullable: false),
                    Group_Id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBL_USERGROUPS", x => new { x.User_Id, x.Group_Id });
                });

            migrationBuilder.CreateTable(
                name: "WF_USERS",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LoginName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsSupervisor = table.Column<bool>(type: "bit", nullable: false),
                    PermissionTypeId = table.Column<int>(type: "int", nullable: true),
                    ImagePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Enabled = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WF_USERS", x => x.UserId);
                });
        }

            ///// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WF_CONFIGRATIONPROCESSSTEPS");

            migrationBuilder.DropTable(
                name: "WF_GROUPS");

            migrationBuilder.DropTable(
                name: "WF_INTEGRATIONSTATUS");

            migrationBuilder.DropTable(
                name: "WF_INTEGRATIONSYSTEMS");

            migrationBuilder.DropTable(
                name: "WF_PROCESSES");

            migrationBuilder.DropTable(
                name: "WF_PROCESSINSTANCE");

            migrationBuilder.DropTable(
                name: "WF_PROCESSINSTANCESTEPS");

            migrationBuilder.DropTable(
                name: "WF_PROCESSTYPES");

            migrationBuilder.DropTable(
                name: "WF_STEPPROPERTIESVALUES");

            migrationBuilder.DropTable(
                name: "WF_STEPTYPEPROPERTIES");

            migrationBuilder.DropTable(
                name: "WF_STEPTYPES");

            migrationBuilder.DropTable(
                name: "WF_USERGROUPS");

            migrationBuilder.DropTable(
                name: "WF_USERS");
        }
    }
}
