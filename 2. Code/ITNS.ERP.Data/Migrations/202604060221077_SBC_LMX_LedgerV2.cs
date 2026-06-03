namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_LMX_LedgerV2 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_ConfigurationLedgerLMX",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        EnableDistributionCost = c.Boolean(nullable: false),
                        DistributionCost = c.Decimal(nullable: false, precision: 18, scale: 2),
                        EnableFinanceCost = c.Boolean(nullable: false),
                        FinanceCostIn = c.Decimal(nullable: false, precision: 18, scale: 2),
                        FinanceCostOut = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .Index(t => t.Cat_CompanyId_FK);
            
            AddColumn("dbo.Tb_Sys_TypeInvoiceProvider", "Cat_ExpenseGroupId_FK", c => c.Int());
            AddColumn("dbo.Tb_PP_Invoice", "Cat_ExpenseGroupId_FK", c => c.Int());
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "FinanceIn", c => c.Decimal(nullable: false, precision: 18, scale: 4));
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "FinanceOut", c => c.Decimal(nullable: false, precision: 18, scale: 4));
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "ValorKG_Mxn", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "DistributionCost_SubtotalMXN", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "DistributionCost_TaxMXN", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "DistributionCost_TotalMXN", c => c.Decimal(precision: 18, scale: 6));
            CreateIndex("dbo.Tb_Sys_TypeInvoiceProvider", "Cat_ExpenseGroupId_FK");
            CreateIndex("dbo.Tb_PP_Invoice", "Cat_ExpenseGroupId_FK");
            AddForeignKey("dbo.Tb_PP_Invoice", "Cat_ExpenseGroupId_FK", "dbo.Tb_Cat_OperatingExpenseGroup", "Id");
            AddForeignKey("dbo.Tb_Sys_TypeInvoiceProvider", "Cat_ExpenseGroupId_FK", "dbo.Tb_Cat_OperatingExpenseGroup", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_ConfigurationLedgerLMX", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Sys_TypeInvoiceProvider", "Cat_ExpenseGroupId_FK", "dbo.Tb_Cat_OperatingExpenseGroup");
            DropForeignKey("dbo.Tb_PP_Invoice", "Cat_ExpenseGroupId_FK", "dbo.Tb_Cat_OperatingExpenseGroup");
            DropIndex("dbo.Tb_Cat_ConfigurationLedgerLMX", new[] { "Cat_CompanyId_FK" });
            DropIndex("dbo.Tb_PP_Invoice", new[] { "Cat_ExpenseGroupId_FK" });
            DropIndex("dbo.Tb_Sys_TypeInvoiceProvider", new[] { "Cat_ExpenseGroupId_FK" });
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "DistributionCost_TotalMXN");
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "DistributionCost_TaxMXN");
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "DistributionCost_SubtotalMXN");
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "ValorKG_Mxn");
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "FinanceOut");
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "FinanceIn");
            DropColumn("dbo.Tb_PP_Invoice", "Cat_ExpenseGroupId_FK");
            DropColumn("dbo.Tb_Sys_TypeInvoiceProvider", "Cat_ExpenseGroupId_FK");
            DropTable("dbo.Tb_Cat_ConfigurationLedgerLMX");
        }
    }
}
