namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_PerDiemFormat : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_PerDiemFormatTicket",
                c => new
                    {
                        FolioId_FK = c.Int(nullable: false),
                        PerDiemFormatId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        User_Id = c.Int(),
                    })
                .PrimaryKey(t => new { t.FolioId_FK, t.PerDiemFormatId_FK })
                .ForeignKey("dbo.Tb_Sv_Folios", t => t.FolioId_FK)
                .ForeignKey("dbo.Tb_PerDiemFormat", t => t.PerDiemFormatId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.User_Id)
                .Index(t => t.FolioId_FK)
                .Index(t => t.PerDiemFormatId_FK)
                .Index(t => t.User_Id);
            
            CreateTable(
                "dbo.Tb_PerDiemFormat",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CompanyId_FK = c.Int(nullable: false),
                        Folio = c.Int(nullable: false),
                        CurrencyId_FK = c.Int(nullable: false),
                        TypeDiem = c.Int(nullable: false),
                        Status = c.Int(nullable: false),
                        Flights = c.Boolean(nullable: false),
                        PerDiemLodging = c.Int(nullable: false),
                        Deposit = c.Boolean(nullable: false),
                        AccommodaAtionmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        OriginId_FK = c.Int(nullable: false),
                        DestinationId_FK = c.Int(nullable: false),
                        DateDeparture = c.DateTime(nullable: false),
                        DateReturn = c.DateTime(nullable: false),
                        Reason = c.String(nullable: false),
                        ContractExcepcionServiceId_FK = c.Int(nullable: false),
                        Transport = c.Boolean(nullable: false),
                        TypeTransportId_Fk = c.Int(nullable: false),
                        Food = c.Boolean(nullable: false),
                        Taxis = c.Boolean(nullable: false),
                        ExpensesPurchaseCash = c.Boolean(nullable: false),
                        ReasonExpensesPurchaseCash = c.String(),
                        TravelDays = c.Int(nullable: false),
                        TransportAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        FoodAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TaxisAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TollboothAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CashAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TotalDepositAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ExtraAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TotalExpenditureProject = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_City", t => t.DestinationId_FK)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.CompanyId_FK)
                .ForeignKey("dbo.Tb_Cat_ContractExceptionService", t => t.ContractExcepcionServiceId_FK)
                .ForeignKey("dbo.Tb_Cat_Currency", t => t.CurrencyId_FK)
                .ForeignKey("dbo.Tb_Cat_TypeOfTransport", t => t.TypeTransportId_Fk)
                .Index(t => t.CompanyId_FK)
                .Index(t => t.CurrencyId_FK)
                .Index(t => t.DestinationId_FK)
                .Index(t => t.ContractExcepcionServiceId_FK)
                .Index(t => t.TypeTransportId_Fk);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PerDiemFormatTicket", "User_Id", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_PerDiemFormatTicket", "PerDiemFormatId_FK", "dbo.Tb_PerDiemFormat");
            DropForeignKey("dbo.Tb_PerDiemFormat", "TypeTransportId_Fk", "dbo.Tb_Cat_TypeOfTransport");
            DropForeignKey("dbo.Tb_PerDiemFormat", "CurrencyId_FK", "dbo.Tb_Cat_Currency");
            DropForeignKey("dbo.Tb_PerDiemFormat", "ContractExcepcionServiceId_FK", "dbo.Tb_Cat_ContractExceptionService");
            DropForeignKey("dbo.Tb_PerDiemFormat", "CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_PerDiemFormat", "DestinationId_FK", "dbo.Tb_Cat_City");
            DropForeignKey("dbo.Tb_PerDiemFormatTicket", "FolioId_FK", "dbo.Tb_Sv_Folios");
            DropIndex("dbo.Tb_PerDiemFormat", new[] { "TypeTransportId_Fk" });
            DropIndex("dbo.Tb_PerDiemFormat", new[] { "ContractExcepcionServiceId_FK" });
            DropIndex("dbo.Tb_PerDiemFormat", new[] { "DestinationId_FK" });
            DropIndex("dbo.Tb_PerDiemFormat", new[] { "CurrencyId_FK" });
            DropIndex("dbo.Tb_PerDiemFormat", new[] { "CompanyId_FK" });
            DropIndex("dbo.Tb_PerDiemFormatTicket", new[] { "User_Id" });
            DropIndex("dbo.Tb_PerDiemFormatTicket", new[] { "PerDiemFormatId_FK" });
            DropIndex("dbo.Tb_PerDiemFormatTicket", new[] { "FolioId_FK" });
            DropTable("dbo.Tb_PerDiemFormat");
            DropTable("dbo.Tb_PerDiemFormatTicket");
        }
    }
}
