namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_phone_number_posItems : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_RetailTypeSale", "IsChips", c => c.Boolean(defaultValue:false));
            AddColumn("dbo.Tb_SA_POSItems", "PhoneNumber", c => c.String(maxLength: 10));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_POSItems", "PhoneNumber");
            DropColumn("dbo.Tb_Cat_RetailTypeSale", "IsChips");
        }
    }
}
