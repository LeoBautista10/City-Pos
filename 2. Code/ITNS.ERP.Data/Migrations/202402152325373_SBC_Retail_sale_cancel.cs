namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Retail_sale_cancel : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_RetailTypeSale", "ItsACancel", c => c.Boolean(nullable: false,defaultValue:false));
            AddColumn("dbo.Tb_Cat_RetailTypeSale", "ItsALayaway", c => c.Boolean(nullable: false,defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_RetailTypeSale", "ItsALayaway");
            DropColumn("dbo.Tb_Cat_RetailTypeSale", "ItsACancel");
        }
    }
}
