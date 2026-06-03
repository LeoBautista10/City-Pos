namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_MaxPaymentPerDay_Tb_Cat_RetailTypeSale : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_RetailTypeSale", "IsMaxPaymentPerDay", c => c.Boolean(nullable: false,defaultValue:false));
            AddColumn("dbo.Tb_Cat_RetailTypeSale", "MaxPaymentPerDay", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_RetailTypeSale", "MaxPaymentPerDay");
            DropColumn("dbo.Tb_Cat_RetailTypeSale", "IsMaxPaymentPerDay");
        }
    }
}
