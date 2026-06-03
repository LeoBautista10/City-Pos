namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Add_tb_ExitNotes : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_SA_ExitNoteItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Sa_SaleItemId_FK = c.Int(nullable: false),
                        Index = c.Int(nullable: false),
                        NetWeight = c.Decimal(nullable: false, precision: 18, scale: 4),
                        Tara = c.Decimal(precision: 18, scale: 4),
                        TotalWeight = c.Decimal(nullable: false, precision: 18, scale: 4),
                        Completed = c.Boolean(nullable: false),
                        UnitPrice = c.Decimal(precision: 18, scale: 6),
                        FileNetWeigth = c.String(maxLength: 500),
                        FileTare = c.String(maxLength: 500),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_SA_SaleItem", t => t.Sa_SaleItemId_FK)
                .Index(t => t.Sa_SaleItemId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_ExitNoteItem", "Sa_SaleItemId_FK", "dbo.Tb_SA_SaleItem");
            DropIndex("dbo.Tb_SA_ExitNoteItem", new[] { "Sa_SaleItemId_FK" });
            DropTable("dbo.Tb_SA_ExitNoteItem");
        }
    }
}
