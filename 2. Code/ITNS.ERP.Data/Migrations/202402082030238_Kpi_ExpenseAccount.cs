namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Kpi_ExpenseAccount : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Kpi_ExpenseAcount",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Total = c.Decimal(nullable: false, precision: 18, scale: 2),
                        AccountCode = c.String(nullable: false),
                        AccountId_FK = c.Int(nullable: false),
                        Kpi_ExpensePOId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Account", t => t.AccountId_FK)
                .ForeignKey("dbo.Tb_Kpi_ExpensePO", t => t.Kpi_ExpensePOId_FK)
                .Index(t => t.AccountId_FK)
                .Index(t => t.Kpi_ExpensePOId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Kpi_ExpenseAcount", "Kpi_ExpensePOId_FK", "dbo.Tb_Kpi_ExpensePO");
            DropForeignKey("dbo.Tb_Kpi_ExpenseAcount", "AccountId_FK", "dbo.Tb_Cat_Account");
            DropIndex("dbo.Tb_Kpi_ExpenseAcount", new[] { "Kpi_ExpensePOId_FK" });
            DropIndex("dbo.Tb_Kpi_ExpenseAcount", new[] { "AccountId_FK" });
            DropTable("dbo.Tb_Kpi_ExpenseAcount");
        }
    }
}
