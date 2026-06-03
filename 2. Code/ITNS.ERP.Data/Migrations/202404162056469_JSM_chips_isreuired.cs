namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_chips_isreuired : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cat_RetailTypeSale", "IsChips", c => c.Boolean(nullable: false,defaultValue:false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cat_RetailTypeSale", "IsChips", c => c.Boolean());
        }
    }
}
