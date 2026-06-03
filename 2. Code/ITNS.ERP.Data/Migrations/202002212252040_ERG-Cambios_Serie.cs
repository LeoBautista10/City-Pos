namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERGCambios_Serie : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "AutogenerateSeries", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "StartAutogenerateSeries", c => c.Int());
            AlterColumn("dbo.Tb_WHS_Warehouse_LotItem", "Serial", c => c.String(maxLength: 30));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_WHS_Warehouse_LotItem", "Serial", c => c.Int());
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "StartAutogenerateSeries");
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "AutogenerateSeries");
        }
    }
}
