namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CurrencyBill : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_CurrencyBill",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CurrencyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 20),
                        Name = c.String(nullable: false, maxLength: 120),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Currency", t => t.Cat_CurrencyId_FK)
                .Index(t => t.Cat_CurrencyId_FK)
                .Index(t => t.Code, unique: true);
            
            CreateTable(
                "dbo.Tb_POS_WithdrawalBill",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        POS_WithdrawalId_FK = c.Int(nullable: false),
                        Cat_CurrencyBillId_FK = c.Int(nullable: false),
                        Total = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_CurrencyBill", t => t.Cat_CurrencyBillId_FK)
                .ForeignKey("dbo.Tb_POS_Withdrawal", t => t.POS_WithdrawalId_FK)
                .Index(t => t.POS_WithdrawalId_FK)
                .Index(t => t.Cat_CurrencyBillId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_POS_WithdrawalBill", "POS_WithdrawalId_FK", "dbo.Tb_POS_Withdrawal");
            DropForeignKey("dbo.Tb_POS_WithdrawalBill", "Cat_CurrencyBillId_FK", "dbo.Tb_Cat_CurrencyBill");
            DropForeignKey("dbo.Tb_Cat_CurrencyBill", "Cat_CurrencyId_FK", "dbo.Tb_Cat_Currency");
            DropIndex("dbo.Tb_POS_WithdrawalBill", new[] { "Cat_CurrencyBillId_FK" });
            DropIndex("dbo.Tb_POS_WithdrawalBill", new[] { "POS_WithdrawalId_FK" });
            DropIndex("dbo.Tb_Cat_CurrencyBill", new[] { "Code" });
            DropIndex("dbo.Tb_Cat_CurrencyBill", new[] { "Cat_CurrencyId_FK" });
            DropTable("dbo.Tb_POS_WithdrawalBill");
            DropTable("dbo.Tb_Cat_CurrencyBill");
        }
    }
}
