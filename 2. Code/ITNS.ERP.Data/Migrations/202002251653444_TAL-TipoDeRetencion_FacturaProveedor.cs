namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TALTipoDeRetencion_FacturaProveedor : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PP_Invoice", "Cat_ValueTaxesId_FK", c => c.Int());
            CreateIndex("dbo.Tb_PP_Invoice", "Cat_ValueTaxesId_FK");
            AddForeignKey("dbo.Tb_PP_Invoice", "Cat_ValueTaxesId_FK", "dbo.Tb_Cat_ValueTaxes", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PP_Invoice", "Cat_ValueTaxesId_FK", "dbo.Tb_Cat_ValueTaxes");
            DropIndex("dbo.Tb_PP_Invoice", new[] { "Cat_ValueTaxesId_FK" });
            DropColumn("dbo.Tb_PP_Invoice", "Cat_ValueTaxesId_FK");
        }
    }
}
