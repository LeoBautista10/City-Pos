namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_POS_FOlio : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_SA_POS", new[] { "Cat_CompanyId_FK", "Folio" });
            AddColumn("dbo.Tb_WHS_Warehouse", "POS_NextFolio", c => c.Double());
            AddColumn("dbo.Tb_WHS_Warehouse_Historical", "ExtraInfo", c => c.String(maxLength: 20));
            AlterColumn("dbo.Tb_SA_POS", "Folio", c => c.String(nullable: false, maxLength: 15));
            CreateIndex("dbo.Tb_SA_POS", new[] { "Cat_CompanyId_FK", "Folio" });
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_SA_POS", new[] { "Cat_CompanyId_FK", "Folio" });
            AlterColumn("dbo.Tb_SA_POS", "Folio", c => c.Int(nullable: false));
            DropColumn("dbo.Tb_WHS_Warehouse_Historical", "ExtraInfo");
            DropColumn("dbo.Tb_WHS_Warehouse", "POS_NextFolio");
            CreateIndex("dbo.Tb_SA_POS", new[] { "Cat_CompanyId_FK", "Folio" });
        }
    }
}
