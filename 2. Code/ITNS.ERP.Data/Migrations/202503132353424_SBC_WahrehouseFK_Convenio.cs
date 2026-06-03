namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_WahrehouseFK_Convenio : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_WHS_Warehouse", "Cat_Cre_ConvenioId_FK", c => c.Int());
            CreateIndex("dbo.Tb_WHS_Warehouse", "Cat_Cre_ConvenioId_FK");
            AddForeignKey("dbo.Tb_WHS_Warehouse", "Cat_Cre_ConvenioId_FK", "dbo.Tb_Cre_Convenio", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_WHS_Warehouse", "Cat_Cre_ConvenioId_FK", "dbo.Tb_Cre_Convenio");
            DropIndex("dbo.Tb_WHS_Warehouse", new[] { "Cat_Cre_ConvenioId_FK" });
            DropColumn("dbo.Tb_WHS_Warehouse", "Cat_Cre_ConvenioId_FK");
        }
    }
}
