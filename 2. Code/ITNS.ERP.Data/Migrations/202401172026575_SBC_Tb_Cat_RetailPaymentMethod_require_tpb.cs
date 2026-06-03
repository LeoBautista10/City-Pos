namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Tb_Cat_RetailPaymentMethod_require_tpb : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_RetailPaymentMethod", "TpbRequired", c => c.Boolean(nullable: false,defaultValue:false));
            AddColumn("dbo.Tb_Cat_RetailPaymentMethod", "FolioIneRequired", c => c.Boolean(nullable: false,defaultValue:false));
            DropColumn("dbo.Tb_Cat_RetailTypeSale", "TpbRequired");
            DropColumn("dbo.Tb_Cat_RetailTypeSale", "FolioIneRequired");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cat_RetailTypeSale", "FolioIneRequired", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_RetailTypeSale", "TpbRequired", c => c.Boolean(nullable: false));
            DropColumn("dbo.Tb_Cat_RetailPaymentMethod", "FolioIneRequired");
            DropColumn("dbo.Tb_Cat_RetailPaymentMethod", "TpbRequired");
        }
    }
}
