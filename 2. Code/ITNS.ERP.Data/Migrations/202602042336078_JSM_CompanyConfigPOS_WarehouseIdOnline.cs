namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_CompanyConfigPOS_WarehouseIdOnline : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "WHS_WarehouseIdOnline_FK", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "WHS_WarehouseIdOnline_FK");
        }
    }
}
