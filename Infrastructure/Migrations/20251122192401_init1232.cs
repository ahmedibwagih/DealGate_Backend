using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class init1232 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropTable(
            //    name: "WF_CONFIGRATIONPROCESSSTEPS");

            //migrationBuilder.DropTable(
            //    name: "WF_GROUPS");

            //migrationBuilder.DropTable(
            //    name: "WF_INTEGRATIONSTATUS");

            //migrationBuilder.DropTable(
            //    name: "WF_INTEGRATIONSYSTEMS");

            //migrationBuilder.DropTable(
            //    name: "WF_PROCESSES");

            //migrationBuilder.DropTable(
            //    name: "WF_PROCESSINSTANCE");

            //migrationBuilder.DropTable(
            //    name: "WF_PROCESSINSTANCESTEPS");

            //migrationBuilder.DropTable(
            //    name: "WF_PROCESSTYPES");

            //migrationBuilder.DropTable(
            //    name: "WF_STEPPROPERTIESVALUES");

            //migrationBuilder.DropTable(
            //    name: "WF_STEPTYPEPROPERTIES");

            //migrationBuilder.DropTable(
            //    name: "WF_STEPTYPES");

            //migrationBuilder.DropTable(
            //    name: "WF_USERGROUPS");

            //migrationBuilder.DropTable(
            //    name: "WF_USERS");

            //migrationBuilder.CreateTable(
            //    name: "DeliveryTimes",
            //    columns: table => new
            //    {
            //        ID = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        TimeLabel = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
            //        IsActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK__Delivery__3214EC2702ECF744", x => x.ID);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "Offers",
            //    columns: table => new
            //    {
            //        ID = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        OfferName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
            //        Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        BasePrice = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
            //        IsActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
            //        CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK__Offers__3214EC275006150D", x => x.ID);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "Products",
            //    columns: table => new
            //    {
            //        ID = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        ProductName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
            //        PurchasePrice = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
            //        SalePrice = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
            //        IsActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
            //        CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK__Products__3214EC27A5024498", x => x.ID);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "Regions",
            //    columns: table => new
            //    {
            //        ID = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        RegionName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK__Regions__3214EC27E5D9C515", x => x.ID);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "OfferProducts",
            //    columns: table => new
            //    {
            //        ID = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        OfferID = table.Column<long>(type: "bigint", nullable: false),
            //        ProductID = table.Column<long>(type: "bigint", nullable: false),
            //        Quantity = table.Column<int>(type: "int", nullable: false, defaultValue: 1)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK__OfferPro__3214EC278D5BA98E", x => x.ID);
            //        table.ForeignKey(
            //            name: "FK__OfferProd__Offer__4E88ABD4",
            //            column: x => x.OfferID,
            //            principalTable: "Offers",
            //            principalColumn: "ID");
            //        table.ForeignKey(
            //            name: "FK__OfferProd__Produ__4F7CD00D",
            //            column: x => x.ProductID,
            //            principalTable: "Products",
            //            principalColumn: "ID");
            //    });

            //migrationBuilder.CreateTable(
            //    name: "Customers",
            //    columns: table => new
            //    {
            //        ID = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
            //        Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
            //        RegionID = table.Column<long>(type: "bigint", nullable: false),
            //        Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
            //        CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK__Customer__3214EC27258C65B3", x => x.ID);
            //        table.ForeignKey(
            //            name: "FK__Customers__Regio__44FF419A",
            //            column: x => x.RegionID,
            //            principalTable: "Regions",
            //            principalColumn: "ID");
            //    });

            //migrationBuilder.CreateTable(
            //    name: "OfferRegions",
            //    columns: table => new
            //    {
            //        ID = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        OfferID = table.Column<long>(type: "bigint", nullable: false),
            //        RegionID = table.Column<long>(type: "bigint", nullable: false),
            //        PriceForRegion = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
            //        IsAvailable = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK__OfferReg__3214EC27345D3AE3", x => x.ID);
            //        table.ForeignKey(
            //            name: "FK__OfferRegi__Offer__534D60F1",
            //            column: x => x.OfferID,
            //            principalTable: "Offers",
            //            principalColumn: "ID");
            //        table.ForeignKey(
            //            name: "FK__OfferRegi__Regio__5441852A",
            //            column: x => x.RegionID,
            //            principalTable: "Regions",
            //            principalColumn: "ID");
            //    });

            //migrationBuilder.CreateTable(
            //    name: "Orders",
            //    columns: table => new
            //    {
            //        ID = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        CustomerID = table.Column<long>(type: "bigint", nullable: false),
            //        DeliveryTimeID = table.Column<long>(type: "bigint", nullable: false),
            //        OrderDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
            //        TotalAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
            //        Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, defaultValue: "Pending")
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK__Orders__3214EC2776FF0584", x => x.ID);
            //        table.ForeignKey(
            //            name: "FK__Orders__Customer__49C3F6B7",
            //            column: x => x.CustomerID,
            //            principalTable: "Customers",
            //            principalColumn: "ID");
            //        table.ForeignKey(
            //            name: "FK__Orders__Delivery__4AB81AF0",
            //            column: x => x.DeliveryTimeID,
            //            principalTable: "DeliveryTimes",
            //            principalColumn: "ID");
            //    });

            //migrationBuilder.CreateTable(
            //    name: "OrderItems",
            //    columns: table => new
            //    {
            //        ID = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        OrderID = table.Column<long>(type: "bigint", nullable: false),
            //        OfferID = table.Column<long>(type: "bigint", nullable: false),
            //        Quantity = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
            //        PriceAtOrder = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK__OrderIte__3214EC27C7663036", x => x.ID);
            //        table.ForeignKey(
            //            name: "FK__OrderItem__Offer__59063A47",
            //            column: x => x.OfferID,
            //            principalTable: "Offers",
            //            principalColumn: "ID");
            //        table.ForeignKey(
            //            name: "FK__OrderItem__Order__5812160E",
            //            column: x => x.OrderID,
            //            principalTable: "Orders",
            //            principalColumn: "ID");
            //    });

            //migrationBuilder.CreateIndex(
            //    name: "IX_Customers_RegionID",
            //    table: "Customers",
            //    column: "RegionID");

            //migrationBuilder.CreateIndex(
            //    name: "IX_OfferProducts_OfferID",
            //    table: "OfferProducts",
            //    column: "OfferID");

            //migrationBuilder.CreateIndex(
            //    name: "IX_OfferProducts_ProductID",
            //    table: "OfferProducts",
            //    column: "ProductID");

            //migrationBuilder.CreateIndex(
            //    name: "IX_OfferRegions_OfferID",
            //    table: "OfferRegions",
            //    column: "OfferID");

            //migrationBuilder.CreateIndex(
            //    name: "IX_OfferRegions_RegionID",
            //    table: "OfferRegions",
            //    column: "RegionID");

            //migrationBuilder.CreateIndex(
            //    name: "IX_OrderItems_OfferID",
            //    table: "OrderItems",
            //    column: "OfferID");

            //migrationBuilder.CreateIndex(
            //    name: "IX_OrderItems_OrderID",
            //    table: "OrderItems",
            //    column: "OrderID");

            //migrationBuilder.CreateIndex(
            //    name: "IX_Orders_CustomerID",
            //    table: "Orders",
            //    column: "CustomerID");

            //migrationBuilder.CreateIndex(
            //    name: "IX_Orders_DeliveryTimeID",
            //    table: "Orders",
            //    column: "DeliveryTimeID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
        //    migrationBuilder.DropTable(
        //        name: "OfferProducts");

        //    migrationBuilder.DropTable(
        //        name: "OfferRegions");

        //    migrationBuilder.DropTable(
        //        name: "OrderItems");

        //    migrationBuilder.DropTable(
        //        name: "Products");

        //    migrationBuilder.DropTable(
        //        name: "Offers");

        //    migrationBuilder.DropTable(
        //        name: "Orders");

        //    migrationBuilder.DropTable(
        //        name: "Customers");

        //    migrationBuilder.DropTable(
        //        name: "DeliveryTimes");

        //    migrationBuilder.DropTable(
        //        name: "Regions");

        //    migrationBuilder.CreateTable(
        //        name: "WF_CONFIGRATIONPROCESSSTEPS",
        //        columns: table => new
        //        {
        //            Id = table.Column<long>(type: "bigint", nullable: false)
        //                .Annotation("SqlServer:Identity", "1, 1"),
        //            Action1 = table.Column<string>(name: "Action#1", type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
        //            Action2 = table.Column<string>(name: "Action#2", type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
        //            Action3 = table.Column<string>(name: "Action#3", type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
        //            Action4 = table.Column<string>(name: "Action#4", type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
        //            Action5 = table.Column<string>(name: "Action#5", type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
        //            Action6 = table.Column<string>(name: "Action#6", type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
        //            Group_Id = table.Column<long>(type: "bigint", nullable: true),
        //            IntegrationPostUrl1 = table.Column<string>(name: "IntegrationPostUrl#1", type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
        //            IntegrationPostUrl2 = table.Column<string>(name: "IntegrationPostUrl#2", type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
        //            IntegrationPostUrl3 = table.Column<string>(name: "IntegrationPostUrl#3", type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
        //            IntegrationPostUrl4 = table.Column<string>(name: "IntegrationPostUrl#4", type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
        //            IntegrationPostUrl5 = table.Column<string>(name: "IntegrationPostUrl#5", type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
        //            IntegrationPostUrl6 = table.Column<string>(name: "IntegrationPostUrl#6", type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
        //            IntegrationStatus_Id = table.Column<long>(type: "bigint", nullable: true),
        //            IntegrationUrl = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
        //            NextStep1 = table.Column<string>(name: "NextStep#1", type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
        //            NextStep2 = table.Column<string>(name: "NextStep#2", type: "nchar(10)", fixedLength: true, maxLength: 10, nullable: true),
        //            NextStep3 = table.Column<string>(name: "NextStep#3", type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
        //            NextStep4 = table.Column<string>(name: "NextStep#4", type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
        //            NextStep5 = table.Column<string>(name: "NextStep#5", type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
        //            NextStep6 = table.Column<string>(name: "NextStep#6", type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
        //            Process_Id = table.Column<long>(type: "bigint", nullable: true),
        //            StepNo = table.Column<int>(type: "int", nullable: true),
        //            StepType_Id = table.Column<long>(type: "bigint", nullable: true)
        //        },
        //        constraints: table =>
        //        {
        //            table.PrimaryKey("PK_TBL_CONFIGRATIONPROCESSSTEPS", x => x.Id);
        //        });

        //    migrationBuilder.CreateTable(
        //        name: "WF_GROUPS",
        //        columns: table => new
        //        {
        //            Id = table.Column<long>(type: "bigint", nullable: false)
        //                .Annotation("SqlServer:Identity", "1, 1"),
        //            GroupName = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
        //            Sys_Id = table.Column<long>(type: "bigint", nullable: true)
        //        },
        //        constraints: table =>
        //        {
        //            table.PrimaryKey("PK_TBL_GROUPS", x => x.Id);
        //        });

        //    migrationBuilder.CreateTable(
        //        name: "WF_INTEGRATIONSTATUS",
        //        columns: table => new
        //        {
        //            Id = table.Column<long>(type: "bigint", nullable: false)
        //                .Annotation("SqlServer:Identity", "1, 1"),
        //            StatusName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true)
        //        },
        //        constraints: table =>
        //        {
        //            table.PrimaryKey("PK_TBL_INTEGRATION_STATUS", x => x.Id);
        //        });

        //    migrationBuilder.CreateTable(
        //        name: "WF_INTEGRATIONSYSTEMS",
        //        columns: table => new
        //        {
        //            Id = table.Column<long>(type: "bigint", nullable: false)
        //                .Annotation("SqlServer:Identity", "1, 1"),
        //            Description = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: true),
        //            IntegrationSystemName = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: true)
        //        },
        //        constraints: table =>
        //        {
        //            table.PrimaryKey("PK_TBL_INTEGRATIONSYSTEMS", x => x.Id);
        //        });

        //    migrationBuilder.CreateTable(
        //        name: "WF_PROCESSES",
        //        columns: table => new
        //        {
        //            Id = table.Column<long>(type: "bigint", nullable: false)
        //                .Annotation("SqlServer:Identity", "1, 1"),
        //            Description = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
        //            Design_Json = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
        //            IsActive = table.Column<bool>(type: "bit", nullable: true),
        //            ProcessDate = table.Column<DateTime>(type: "datetime", nullable: true),
        //            ProcessName = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
        //            ProcessType_Id = table.Column<long>(type: "bigint", nullable: true),
        //            Sys_Id = table.Column<long>(type: "bigint", nullable: true)
        //        },
        //        constraints: table =>
        //        {
        //            table.PrimaryKey("PK_TBL_PROCESSES", x => x.Id);
        //        });

        //    migrationBuilder.CreateTable(
        //        name: "WF_PROCESSINSTANCE",
        //        columns: table => new
        //        {
        //            Id = table.Column<long>(type: "bigint", nullable: false)
        //                .Annotation("SqlServer:Identity", "1, 1"),
        //            EndDate = table.Column<DateTime>(type: "datetime", nullable: true),
        //            IsActive = table.Column<bool>(type: "bit", nullable: true),
        //            KeyValues = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
        //            Process_Id = table.Column<long>(type: "bigint", nullable: true),
        //            StartDate = table.Column<DateTime>(type: "datetime", nullable: true),
        //            User_Id = table.Column<long>(type: "bigint", nullable: true)
        //        },
        //        constraints: table =>
        //        {
        //            table.PrimaryKey("PK_TBL_PROCESSINSTANCE", x => x.Id);
        //        });

        //    migrationBuilder.CreateTable(
        //        name: "WF_PROCESSINSTANCESTEPS",
        //        columns: table => new
        //        {
        //            Id = table.Column<long>(type: "bigint", nullable: false)
        //                .Annotation("SqlServer:Identity", "1, 1"),
        //            Action = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
        //            ConfigProcStep_Id = table.Column<long>(type: "bigint", nullable: true),
        //            DesignLocation = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
        //            EndDate = table.Column<DateTime>(type: "datetime", nullable: true),
        //            IsFinished = table.Column<bool>(type: "bit", nullable: true),
        //            ProcessInstance_Id = table.Column<long>(type: "bigint", nullable: true),
        //            RequiredKeyValues = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
        //            StartDate = table.Column<DateTime>(type: "datetime", nullable: true),
        //            User_Id = table.Column<long>(type: "bigint", nullable: true)
        //        },
        //        constraints: table =>
        //        {
        //            table.PrimaryKey("PK_TBL_PROCESSINSTANCESTEPS", x => x.Id);
        //        });

        //    migrationBuilder.CreateTable(
        //        name: "WF_PROCESSTYPES",
        //        columns: table => new
        //        {
        //            Id = table.Column<long>(type: "bigint", nullable: false)
        //                .Annotation("SqlServer:Identity", "1, 1"),
        //            ProcessTypeName = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: true)
        //        },
        //        constraints: table =>
        //        {
        //            table.PrimaryKey("PK_TBL_PROCESSTYPES", x => x.Id);
        //        });

        //    migrationBuilder.CreateTable(
        //        name: "WF_STEPPROPERTIESVALUES",
        //        columns: table => new
        //        {
        //            Id = table.Column<long>(type: "bigint", nullable: false)
        //                .Annotation("SqlServer:Identity", "1, 1"),
        //            ProcInstanceStep_Id = table.Column<long>(type: "bigint", nullable: true),
        //            StepTypeProp_Id = table.Column<long>(type: "bigint", nullable: true),
        //            Value = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true)
        //        },
        //        constraints: table =>
        //        {
        //            table.PrimaryKey("PK_TBL_STEPPROPERTIESVALUES", x => x.Id);
        //        });

        //    migrationBuilder.CreateTable(
        //        name: "WF_STEPTYPEPROPERTIES",
        //        columns: table => new
        //        {
        //            Id = table.Column<long>(type: "bigint", nullable: false)
        //                .Annotation("SqlServer:Identity", "1, 1"),
        //            IntegrationUrl = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
        //            StepType_Id = table.Column<long>(type: "bigint", nullable: true),
        //            StepTypePropName = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
        //            StepTypePropType = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true)
        //        },
        //        constraints: table =>
        //        {
        //            table.PrimaryKey("PK_TBL_STEPTYPEPROPERTIES", x => x.Id);
        //        });

        //    migrationBuilder.CreateTable(
        //        name: "WF_STEPTYPES",
        //        columns: table => new
        //        {
        //            Id = table.Column<long>(type: "bigint", nullable: false)
        //                .Annotation("SqlServer:Identity", "1, 1"),
        //            StepName = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: true)
        //        },
        //        constraints: table =>
        //        {
        //            table.PrimaryKey("PK_TBL_STEPTYPES", x => x.Id);
        //        });

        //    migrationBuilder.CreateTable(
        //        name: "WF_USERGROUPS",
        //        columns: table => new
        //        {
        //            User_Id = table.Column<long>(type: "bigint", nullable: false),
        //            Group_Id = table.Column<long>(type: "bigint", nullable: false)
        //        },
        //        constraints: table =>
        //        {
        //            table.PrimaryKey("PK_TBL_USERGROUPS", x => new { x.User_Id, x.Group_Id });
        //        });

        //    migrationBuilder.CreateTable(
        //        name: "WF_USERS",
        //        columns: table => new
        //        {
        //            UserId = table.Column<int>(type: "int", nullable: false)
        //                .Annotation("SqlServer:Identity", "1, 1"),
        //            Enabled = table.Column<bool>(type: "bit", nullable: true),
        //            ImagePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
        //            IsSupervisor = table.Column<bool>(type: "bit", nullable: false),
        //            LoginName = table.Column<string>(type: "nvarchar(max)", nullable: true),
        //            Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
        //            PermissionTypeId = table.Column<int>(type: "int", nullable: true),
        //            UserCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
        //            UserNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
        //            UserNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true)
        //        },
        //        constraints: table =>
        //        {
        //            table.PrimaryKey("PK_WF_USERS", x => x.UserId);
        //        });
        }
    }
}
