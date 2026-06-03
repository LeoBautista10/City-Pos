namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_bit_RetailPaymentMethod : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_RetailPaymentMethod", "IsStringReference", c => c.Boolean(nullable: false,defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_RetailPaymentMethod", "IsStringReference");
        }
    }
}
