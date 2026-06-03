namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreCredito_RetailTypeSaleId_FK_ClubPagoReferencia : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Credito", "RetailTypeSaleId_FK", c => c.Int());
            AddColumn("dbo.Tb_Cre_Credito", "ClubPagoReferencia", c => c.String(maxLength: 50));
            CreateIndex("dbo.Tb_Cre_Credito", "RetailTypeSaleId_FK");
            AddForeignKey("dbo.Tb_Cre_Credito", "RetailTypeSaleId_FK", "dbo.Tb_Cat_RetailTypeSale", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_Credito", "RetailTypeSaleId_FK", "dbo.Tb_Cat_RetailTypeSale");
            DropIndex("dbo.Tb_Cre_Credito", new[] { "RetailTypeSaleId_FK" });
            DropColumn("dbo.Tb_Cre_Credito", "ClubPagoReferencia");
            DropColumn("dbo.Tb_Cre_Credito", "RetailTypeSaleId_FK");
        }
    }
}
