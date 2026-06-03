namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_rename_tb_perdiem_travel_expences : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Tb_PerDiemFormat", newName: "Tb_TravelExpenses");
            DropForeignKey("dbo.Tb_PerDiemFormatTicket", "FolioId_FK", "dbo.Tb_Sv_Folios");
            DropForeignKey("dbo.Tb_PerDiemFormatTicket", "PerDiemFormatId_FK", "dbo.Tb_PerDiemFormat");
            DropForeignKey("dbo.Tb_PerDiemFormatTicket", "Created_User", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_PerDiemFormatTicket", new[] { "FolioId_FK" });
            DropIndex("dbo.Tb_PerDiemFormatTicket", new[] { "PerDiemFormatId_FK" });
            DropIndex("dbo.Tb_PerDiemFormatTicket", new[] { "Created_User" });
            CreateTable(
                "dbo.Tb_TravelExpensesTickets",
                c => new
                    {
                        FolioId_FK = c.Int(nullable: false),
                        TravelExpensesId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => new { t.FolioId_FK, t.TravelExpensesId_FK })
                .ForeignKey("dbo.Tb_Sv_Folios", t => t.FolioId_FK)
                .ForeignKey("dbo.Tb_TravelExpenses", t => t.TravelExpensesId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => t.FolioId_FK)
                .Index(t => t.TravelExpensesId_FK)
                .Index(t => t.Created_User);
            
            DropTable("dbo.Tb_PerDiemFormatTicket");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.Tb_PerDiemFormatTicket",
                c => new
                    {
                        FolioId_FK = c.Int(nullable: false),
                        PerDiemFormatId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => new { t.FolioId_FK, t.PerDiemFormatId_FK });
            
            DropForeignKey("dbo.Tb_TravelExpensesTickets", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_TravelExpensesTickets", "TravelExpensesId_FK", "dbo.Tb_TravelExpenses");
            DropForeignKey("dbo.Tb_TravelExpensesTickets", "FolioId_FK", "dbo.Tb_Sv_Folios");
            DropIndex("dbo.Tb_TravelExpensesTickets", new[] { "Created_User" });
            DropIndex("dbo.Tb_TravelExpensesTickets", new[] { "TravelExpensesId_FK" });
            DropIndex("dbo.Tb_TravelExpensesTickets", new[] { "FolioId_FK" });
            DropTable("dbo.Tb_TravelExpensesTickets");
            CreateIndex("dbo.Tb_PerDiemFormatTicket", "Created_User");
            CreateIndex("dbo.Tb_PerDiemFormatTicket", "PerDiemFormatId_FK");
            CreateIndex("dbo.Tb_PerDiemFormatTicket", "FolioId_FK");
            AddForeignKey("dbo.Tb_PerDiemFormatTicket", "Created_User", "dbo.Tb_Admin_User", "Id");
            AddForeignKey("dbo.Tb_PerDiemFormatTicket", "PerDiemFormatId_FK", "dbo.Tb_PerDiemFormat", "Id");
            AddForeignKey("dbo.Tb_PerDiemFormatTicket", "FolioId_FK", "dbo.Tb_Sv_Folios", "Id");
            RenameTable(name: "dbo.Tb_TravelExpenses", newName: "Tb_PerDiemFormat");
        }
    }
}
