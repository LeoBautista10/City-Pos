namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_AddTb_TravelExpensesExpenseAccount : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_TravelExpensesExpenseAccount",
                c => new
                    {
                        TravelExpensesId_FK = c.Int(nullable: false),
                        Comments = c.String(maxLength: 300),
                        AmountToVerify = c.Decimal(nullable: false, precision: 18, scale: 4),
                        PendingAmountAdministration = c.Decimal(nullable: false, precision: 18, scale: 4),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.TravelExpensesId_FK)
                .ForeignKey("dbo.Tb_TravelExpenses", t => t.TravelExpensesId_FK)
                .Index(t => t.TravelExpensesId_FK);
            
            CreateTable(
                "dbo.Tb_TravelExpensesExpenseAccountItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TravelExpensesExpenseAccountId_FK = c.Int(nullable: false),
                        FileName = c.String(maxLength: 300),
                        TypeFile = c.Int(),
                        Comments = c.String(maxLength: 300),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 4),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_TravelExpensesExpenseAccount", t => t.TravelExpensesExpenseAccountId_FK)
                .Index(t => t.TravelExpensesExpenseAccountId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_TravelExpensesExpenseAccount", "TravelExpensesId_FK", "dbo.Tb_TravelExpenses");
            DropForeignKey("dbo.Tb_TravelExpensesExpenseAccountItem", "TravelExpensesExpenseAccountId_FK", "dbo.Tb_TravelExpensesExpenseAccount");
            DropIndex("dbo.Tb_TravelExpensesExpenseAccountItem", new[] { "TravelExpensesExpenseAccountId_FK" });
            DropIndex("dbo.Tb_TravelExpensesExpenseAccount", new[] { "TravelExpensesId_FK" });
            DropTable("dbo.Tb_TravelExpensesExpenseAccountItem");
            DropTable("dbo.Tb_TravelExpensesExpenseAccount");
        }
    }
}
