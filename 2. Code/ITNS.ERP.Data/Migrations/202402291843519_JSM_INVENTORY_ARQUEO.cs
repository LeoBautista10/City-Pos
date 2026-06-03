namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_INVENTORY_ARQUEO : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Inv_Inventory", "ArqueoInicioId_FK", c => c.Int());
            AddColumn("dbo.Tb_Inv_Inventory", "ArqueoFinId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Inv_Inventory", "ArqueoInicioId_FK");
            CreateIndex("dbo.Tb_Inv_Inventory", "ArqueoFinId_FK");
            AddForeignKey("dbo.Tb_Inv_Inventory", "ArqueoFinId_FK", "dbo.Tb_POS_Arqueos", "Id");
            AddForeignKey("dbo.Tb_Inv_Inventory", "ArqueoInicioId_FK", "dbo.Tb_POS_Arqueos", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Inv_Inventory", "ArqueoInicioId_FK", "dbo.Tb_POS_Arqueos");
            DropForeignKey("dbo.Tb_Inv_Inventory", "ArqueoFinId_FK", "dbo.Tb_POS_Arqueos");
            DropIndex("dbo.Tb_Inv_Inventory", new[] { "ArqueoFinId_FK" });
            DropIndex("dbo.Tb_Inv_Inventory", new[] { "ArqueoInicioId_FK" });
            DropColumn("dbo.Tb_Inv_Inventory", "ArqueoFinId_FK");
            DropColumn("dbo.Tb_Inv_Inventory", "ArqueoInicioId_FK");
        }
    }
}
