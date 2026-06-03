namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Tb_SA_LogisticAcuse : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_SA_LogisticAcuse",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Status = c.Int(nullable: false),
                        SA_SaleItemId_FK = c.Int(nullable: false),
                        DateOfReceipt = c.DateTime(nullable: false),
                        PurcharseOrder = c.String(maxLength: 120),
                        Quantity = c.Decimal(precision: 18, scale: 6),
                        UnitCost = c.Decimal(precision: 18, scale: 6),
                        Cost = c.Decimal(precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_SA_SaleItem", t => t.SA_SaleItemId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => t.SA_SaleItemId_FK)
                .Index(t => t.Created_User);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_LogisticAcuse", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_SA_LogisticAcuse", "SA_SaleItemId_FK", "dbo.Tb_SA_SaleItem");
            DropIndex("dbo.Tb_SA_LogisticAcuse", new[] { "Created_User" });
            DropIndex("dbo.Tb_SA_LogisticAcuse", new[] { "SA_SaleItemId_FK" });
            DropTable("dbo.Tb_SA_LogisticAcuse");
        }
    }
}
