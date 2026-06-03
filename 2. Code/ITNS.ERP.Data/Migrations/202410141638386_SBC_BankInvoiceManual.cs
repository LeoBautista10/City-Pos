namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_BankInvoiceManual : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "ManualInvoiceBankId_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "Bank_Id", c => c.Int());
            CreateIndex("dbo.Tb_Cat_CompanySystemAlteration", "Bank_Id");
            AddForeignKey("dbo.Tb_Cat_CompanySystemAlteration", "Bank_Id", "dbo.Tb_Bk_Bank", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_CompanySystemAlteration", "Bank_Id", "dbo.Tb_Bk_Bank");
            DropIndex("dbo.Tb_Cat_CompanySystemAlteration", new[] { "Bank_Id" });
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "Bank_Id");
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "ManualInvoiceBankId_FK");
        }
    }
}
