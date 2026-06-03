namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PP_TransactionDevolition : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_PP_TransactionDevolution",
                c => new
                    {
                        Bk_BankTransactionId_FK = c.Int(nullable: false),
                        PP_InvoiceId_FK = c.Int(nullable: false),
                        ExchangeRate = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Advance = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => new { t.Bk_BankTransactionId_FK, t.PP_InvoiceId_FK })
                .ForeignKey("dbo.Tb_Bk_Transaction", t => t.Bk_BankTransactionId_FK)
                .ForeignKey("dbo.Tb_PP_Invoice", t => t.PP_InvoiceId_FK)
                .Index(t => t.Bk_BankTransactionId_FK)
                .Index(t => t.PP_InvoiceId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PP_TransactionDevolution", "PP_InvoiceId_FK", "dbo.Tb_PP_Invoice");
            DropForeignKey("dbo.Tb_PP_TransactionDevolution", "Bk_BankTransactionId_FK", "dbo.Tb_Bk_Transaction");
            DropIndex("dbo.Tb_PP_TransactionDevolution", new[] { "PP_InvoiceId_FK" });
            DropIndex("dbo.Tb_PP_TransactionDevolution", new[] { "Bk_BankTransactionId_FK" });
            DropTable("dbo.Tb_PP_TransactionDevolution");
        }
    }
}
