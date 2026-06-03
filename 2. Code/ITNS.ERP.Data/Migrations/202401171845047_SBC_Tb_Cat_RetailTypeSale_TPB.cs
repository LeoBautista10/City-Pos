namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Tb_Cat_RetailTypeSale_TPB : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_RetailTypeSale", "TpbRequired", c => c.Boolean(nullable: false,defaultValue:false));
            AddColumn("dbo.Tb_Cat_RetailTypeSale", "FolioIneRequired", c => c.Boolean(nullable: false,defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_RetailTypeSale", "FolioIneRequired");
            DropColumn("dbo.Tb_Cat_RetailTypeSale", "TpbRequired");
        }
    }
}
