namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class BoxCutTransaction : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_POS_BoxCutTransaction",
                c => new
                    {
                        Bk_BankTransactionId_FK = c.Int(nullable: false),
                        POS_BoxCutId_FK = c.Int(nullable: false),
                        ExchangeRate = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 6),
                    })
                .PrimaryKey(t => new { t.Bk_BankTransactionId_FK, t.POS_BoxCutId_FK })
                .ForeignKey("dbo.Tb_Bk_Transaction", t => t.Bk_BankTransactionId_FK)
                .ForeignKey("dbo.Tb_POS_BoxCut", t => t.POS_BoxCutId_FK)
                .Index(t => t.Bk_BankTransactionId_FK)
                .Index(t => t.POS_BoxCutId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_POS_BoxCutTransaction", "POS_BoxCutId_FK", "dbo.Tb_POS_BoxCut");
            DropForeignKey("dbo.Tb_POS_BoxCutTransaction", "Bk_BankTransactionId_FK", "dbo.Tb_Bk_Transaction");
            DropIndex("dbo.Tb_POS_BoxCutTransaction", new[] { "POS_BoxCutId_FK" });
            DropIndex("dbo.Tb_POS_BoxCutTransaction", new[] { "Bk_BankTransactionId_FK" });
            DropTable("dbo.Tb_POS_BoxCutTransaction");
        }
    }
}
