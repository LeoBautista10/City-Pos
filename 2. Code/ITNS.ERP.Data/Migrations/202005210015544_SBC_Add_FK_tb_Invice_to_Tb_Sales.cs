namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Add_FK_tb_Invice_to_Tb_Sales : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_CFDI_Invoice", "SA_SaleReferenceId_FK", c => c.Int());
            CreateIndex("dbo.Tb_CFDI_Invoice", "SA_SaleReferenceId_FK");
            AddForeignKey("dbo.Tb_CFDI_Invoice", "SA_SaleReferenceId_FK", "dbo.Tb_SA_Sale", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_CFDI_Invoice", "SA_SaleReferenceId_FK", "dbo.Tb_SA_Sale");
            DropIndex("dbo.Tb_CFDI_Invoice", new[] { "SA_SaleReferenceId_FK" });
            DropColumn("dbo.Tb_CFDI_Invoice", "SA_SaleReferenceId_FK");
        }
    }
}
