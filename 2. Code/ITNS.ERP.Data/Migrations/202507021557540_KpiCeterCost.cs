namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class KpiCeterCost : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Kpi_CenterCostExp",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Date = c.DateTime(nullable: false),
                        Cat_DepId_FK = c.Int(nullable: false),
                        Cat_AccountId_FK = c.Int(nullable: false),
                        PPInvoiceId_FK = c.Int(),
                        UserId_FK = c.Int(),
                        CenterCost = c.String(),
                        Total = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Account", t => t.Cat_AccountId_FK)
                .ForeignKey("dbo.Tb_Cat_Department", t => t.Cat_DepId_FK)
                .ForeignKey("dbo.Tb_PP_Invoice", t => t.PPInvoiceId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.UserId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => t.Cat_DepId_FK)
                .Index(t => t.Cat_AccountId_FK)
                .Index(t => t.PPInvoiceId_FK)
                .Index(t => t.UserId_FK)
                .Index(t => t.Created_User);
            
            AddColumn("dbo.Tb_Cat_Account", "CenterCost", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Kpi_CenterCostExp", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Kpi_CenterCostExp", "UserId_FK", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Kpi_CenterCostExp", "PPInvoiceId_FK", "dbo.Tb_PP_Invoice");
            DropForeignKey("dbo.Tb_Kpi_CenterCostExp", "Cat_DepId_FK", "dbo.Tb_Cat_Department");
            DropForeignKey("dbo.Tb_Kpi_CenterCostExp", "Cat_AccountId_FK", "dbo.Tb_Cat_Account");
            DropIndex("dbo.Tb_Kpi_CenterCostExp", new[] { "Created_User" });
            DropIndex("dbo.Tb_Kpi_CenterCostExp", new[] { "UserId_FK" });
            DropIndex("dbo.Tb_Kpi_CenterCostExp", new[] { "PPInvoiceId_FK" });
            DropIndex("dbo.Tb_Kpi_CenterCostExp", new[] { "Cat_AccountId_FK" });
            DropIndex("dbo.Tb_Kpi_CenterCostExp", new[] { "Cat_DepId_FK" });
            DropColumn("dbo.Tb_Cat_Account", "CenterCost");
            DropTable("dbo.Tb_Kpi_CenterCostExp");
        }
    }
}
