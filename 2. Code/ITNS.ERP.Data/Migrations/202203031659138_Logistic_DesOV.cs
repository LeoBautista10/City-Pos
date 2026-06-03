namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Logistic_DesOV : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_LO_DesOV",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Logistic_DestinyId_FK = c.Int(nullable: false),
                        SA_SaleId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_LO_Destiny", t => t.Logistic_DestinyId_FK)
                .ForeignKey("dbo.Tb_SA_Sale", t => t.SA_SaleId_FK)
                .Index(t => t.Logistic_DestinyId_FK)
                .Index(t => t.SA_SaleId_FK);
            
            AddColumn("dbo.Tb_PP_Invoice", "SAT_WayToPay", c => c.String());
            AddColumn("dbo.Tb_PP_Invoice", "SAT_PaymentMethod", c => c.String());
            AddColumn("dbo.Tb_PP_Invoice", "SAT_UseCFDI", c => c.String());
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_LO_DesOV", "SA_SaleId_FK", "dbo.Tb_SA_Sale");
            DropForeignKey("dbo.Tb_LO_DesOV", "Logistic_DestinyId_FK", "dbo.Tb_LO_Destiny");
            DropIndex("dbo.Tb_LO_DesOV", new[] { "SA_SaleId_FK" });
            DropIndex("dbo.Tb_LO_DesOV", new[] { "Logistic_DestinyId_FK" });
            DropColumn("dbo.Tb_PP_Invoice", "SAT_UseCFDI");
            DropColumn("dbo.Tb_PP_Invoice", "SAT_PaymentMethod");
            DropColumn("dbo.Tb_PP_Invoice", "SAT_WayToPay");
            DropTable("dbo.Tb_LO_DesOV");
        }
    }
}
