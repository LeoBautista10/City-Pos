namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Warehoue_tipo_e_impuesto : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_WHS_Warehouse", "Sys_TypeTaxeId_Fk", c => c.Int());
            AddColumn("dbo.Tb_WHS_Warehouse", "ValueTaxesId_Fk", c => c.Int());
            CreateIndex("dbo.Tb_WHS_Warehouse", "Sys_TypeTaxeId_Fk");
            CreateIndex("dbo.Tb_WHS_Warehouse", "ValueTaxesId_Fk");
            AddForeignKey("dbo.Tb_WHS_Warehouse", "Sys_TypeTaxeId_Fk", "dbo.Tb_Sys_ItemTypeTaxes", "Id");
            AddForeignKey("dbo.Tb_WHS_Warehouse", "ValueTaxesId_Fk", "dbo.Tb_Cat_ValueTaxes", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_WHS_Warehouse", "ValueTaxesId_Fk", "dbo.Tb_Cat_ValueTaxes");
            DropForeignKey("dbo.Tb_WHS_Warehouse", "Sys_TypeTaxeId_Fk", "dbo.Tb_Sys_ItemTypeTaxes");
            DropIndex("dbo.Tb_WHS_Warehouse", new[] { "ValueTaxesId_Fk" });
            DropIndex("dbo.Tb_WHS_Warehouse", new[] { "Sys_TypeTaxeId_Fk" });
            DropColumn("dbo.Tb_WHS_Warehouse", "ValueTaxesId_Fk");
            DropColumn("dbo.Tb_WHS_Warehouse", "Sys_TypeTaxeId_Fk");
        }
    }
}
