namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_CreCreConvenioComisionTransacciones : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "Marca", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "Modelo", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "IMEI", c => c.String(maxLength: 50));
            AddColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "VendedorId_FK", c => c.Int());
            AddColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "NombreVendedor", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "Semanalidades", c => c.Int());
            AddColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "ProductoCredito", c => c.String(maxLength: 300));
            CreateIndex("dbo.Tb_Cre_ConvenioComisionTransacciones", "VendedorId_FK");
            AddForeignKey("dbo.Tb_Cre_ConvenioComisionTransacciones", "VendedorId_FK", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_ConvenioComisionTransacciones", "VendedorId_FK", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_Cre_ConvenioComisionTransacciones", new[] { "VendedorId_FK" });
            DropColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "ProductoCredito");
            DropColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "Semanalidades");
            DropColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "NombreVendedor");
            DropColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "VendedorId_FK");
            DropColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "IMEI");
            DropColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "Modelo");
            DropColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "Marca");
        }
    }
}
