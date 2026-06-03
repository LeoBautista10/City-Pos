namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRSC_AgregadoCampo_Company_TablaRQ_ParameterSaleExpense : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", "Cat_CompanyId_FK", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", "Code", c => c.String());
            AddColumn("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", "Name", c => c.String());
            AddColumn("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", "Description", c => c.String());
            AddColumn("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", "Active", c => c.Boolean(nullable: false));
            CreateIndex("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", "Cat_CompanyId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", new[] { "Cat_CompanyId_FK" });
            DropColumn("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", "Active");
            DropColumn("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", "Description");
            DropColumn("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", "Name");
            DropColumn("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", "Code");
            DropColumn("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", "Cat_CompanyId_FK");
        }
    }
}
