using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stock_Management.Migrations
{
    public partial class Stock : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Bill_Details' AND xtype='U')
                CREATE TABLE [Bill_Details] (
                    [Datail_Id] int NOT NULL IDENTITY,
                    [Order_Num] nvarchar(max) NOT NULL,
                    [Order_Master_Id] int NOT NULL,
                    [Item_Name] nvarchar(max) NOT NULL,
                    [HSN] nvarchar(max) NOT NULL,
                    [UnitRate] decimal(18,2) NOT NULL,
                    [Quntity] decimal(18,2) NOT NULL,
                    [Tax_Pre] decimal(18,2) NOT NULL,
                    [Tax_Amt] decimal(18,2) NOT NULL,
                    [Total_Amt] decimal(18,2) NOT NULL,
                    [Status] bit NOT NULL,
                    CONSTRAINT [PK_Bill_Details] PRIMARY KEY ([Datail_Id])
                );
            ");

            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Bill_Master' AND xtype='U')
                CREATE TABLE [Bill_Master] (
                    [Id] int NOT NULL IDENTITY,
                    [Customer_ID] int NOT NULL,
                    [Order_Number] nvarchar(max) NOT NULL,
                    [Item_Tot_Price] decimal(18,2) NOT NULL,
                    [Dis_Amt] decimal(18,2) NOT NULL,
                    [Discount] decimal(18,2) NOT NULL,
                    [Total_Tax] decimal(18,2) NOT NULL,
                    [Grand_total] decimal(18,2) NOT NULL,
                    [Amt_Recived] decimal(18,2) NOT NULL,
                    [Balance_Amt] decimal(18,2) NOT NULL,
                    [Created_On] datetime2 NOT NULL,
                    [Created_By] nvarchar(max) NOT NULL,
                    [Updated_On] nvarchar(max) NOT NULL,
                    [Updated_By] nvarchar(max) NOT NULL,
                    CONSTRAINT [PK_Bill_Master] PRIMARY KEY ([Id])
                );
            ");

            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Bill_Payment' AND xtype='U')
                CREATE TABLE [Bill_Payment] (
                    [Id] int NOT NULL IDENTITY,
                    [Order_Num] nvarchar(max) NOT NULL,
                    [Order_Master_Id] int NOT NULL,
                    [Amount] decimal(18,2) NOT NULL,
                    [PayMode] decimal(18,2) NOT NULL,
                    [Created_On] datetime2 NOT NULL,
                    [Created_By] nvarchar(max) NOT NULL,
                    [Updated_On] nvarchar(max) NOT NULL,
                    [Updated_By] nvarchar(max) NOT NULL,
                    CONSTRAINT [PK_Bill_Payment] PRIMARY KEY ([Id])
                );
            ");

            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Cities' AND xtype='U')
                CREATE TABLE [Cities] (
                    [CityId] int NOT NULL IDENTITY,
                    [CityName] nvarchar(max) NOT NULL,
                    [StateId] int NOT NULL,
                    CONSTRAINT [PK_Cities] PRIMARY KEY ([CityId])
                );
            ");

            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Customer_Details' AND xtype='U')
                CREATE TABLE [Customer_Details] (
                    [Id] int NOT NULL IDENTITY,
                    [Customer_Name] nvarchar(max) NOT NULL,
                    [Mobile] nvarchar(max) NOT NULL,
                    [Address] nvarchar(max) NOT NULL,
                    [State] nvarchar(max) NOT NULL,
                    [City] nvarchar(max) NOT NULL,
                    [GST_No] nvarchar(max) NOT NULL,
                    CONSTRAINT [PK_Customer_Details] PRIMARY KEY ([Id])
                );
            ");

            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='InvoiceNumber' AND xtype='U')
                CREATE TABLE [InvoiceNumber] (
                    [id] int NOT NULL IDENTITY,
                    [year] nvarchar(max) NOT NULL,
                    [lastNumber] int NOT NULL,
                    [Prefix] nvarchar(max) NOT NULL,
                    CONSTRAINT [PK_InvoiceNumber] PRIMARY KEY ([id])
                );
            ");

            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Master_Stock' AND xtype='U')
                CREATE TABLE [Master_Stock] (
                    [Id] int NOT NULL IDENTITY,
                    [Vendor_ID] nvarchar(max) NULL,
                    [Invoice_Number] nvarchar(max) NULL,
                    [Company_Name] nvarchar(max) NULL,
                    [Transpoart_Name] nvarchar(max) NULL,
                    [Item_Total_Amt] decimal(18,2) NULL,
                    [Discount_Amt] decimal(18,2) NULL,
                    [Discount_Pre] decimal(18,2) NULL,
                    [Final_Amt] decimal(18,2) NULL,
                    [Received_Amt] decimal(18,2) NULL,
                    [Balance_Amt] decimal(18,2) NULL,
                    [Create_Date] datetime2 NOT NULL,
                    [Create_By] nvarchar(max) NULL,
                    [Update_On] nvarchar(max) NULL,
                    [Update_By] nvarchar(max) NULL,
                    CONSTRAINT [PK_Master_Stock] PRIMARY KEY ([Id])
                );
            ");

            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='States' AND xtype='U')
                CREATE TABLE [States] (
                    [StateId] int NOT NULL IDENTITY,
                    [StateName] nvarchar(max) NOT NULL,
                    CONSTRAINT [PK_States] PRIMARY KEY ([StateId])
                );
            ");

            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Stock_Detail' AND xtype='U')
                CREATE TABLE [Stock_Detail] (
                    [Detail_Id] int NOT NULL IDENTITY,
                    [Invoice_Number] nvarchar(max) NULL,
                    [Order_MasterId] nvarchar(max) NULL,
                    [Item_Name] nvarchar(max) NULL,
                    [HSN] nvarchar(max) NULL,
                    [UnitRate] decimal(18,2) NULL,
                    [Quantity] decimal(18,2) NULL,
                    [TotalAmount] decimal(18,2) NULL,
                    [Status] bit NULL,
                    CONSTRAINT [PK_Stock_Detail] PRIMARY KEY ([Detail_Id])
                );
            ");

            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Stock_Vendor' AND xtype='U')
                CREATE TABLE [Stock_Vendor] (
                    [ID] int NOT NULL IDENTITY,
                    [Name] nvarchar(max) NOT NULL,
                    [Mobile] nvarchar(max) NOT NULL,
                    [Address] nvarchar(max) NOT NULL,
                    [Email] nvarchar(max) NOT NULL,
                    [Account_Num] nvarchar(max) NOT NULL,
                    [IFSC] nvarchar(max) NOT NULL,
                    [Bank_Name] nvarchar(max) NOT NULL,
                    [Company_Name] nvarchar(max) NOT NULL,
                    [Doc_Upload] nvarchar(max) NOT NULL,
                    CONSTRAINT [PK_Stock_Vendor] PRIMARY KEY ([ID])
                );
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Bill_Details");
            migrationBuilder.DropTable(name: "Bill_Master");
            migrationBuilder.DropTable(name: "Bill_Payment");
            migrationBuilder.DropTable(name: "Cities");
            migrationBuilder.DropTable(name: "Customer_Details");
            migrationBuilder.DropTable(name: "InvoiceNumber");
            migrationBuilder.DropTable(name: "Master_Stock");
            migrationBuilder.DropTable(name: "States");
            migrationBuilder.DropTable(name: "Stock_Detail");
            migrationBuilder.DropTable(name: "Stock_Vendor");
        }
    }
}
