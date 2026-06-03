namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Tb_Cat_RetailCellPhoneMinutes_SKU_MAX : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cat_RetailCellPhoneMinutes", "Sku", c => c.String(maxLength: 70));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cat_RetailCellPhoneMinutes", "Sku", c => c.String(maxLength: 20));
        }
    }
}
