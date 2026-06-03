namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_cat_shipto_add_state_city : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CustomerShipTo", "F_SC_City", c => c.String(maxLength: 50));
            AddColumn("dbo.Tb_Cat_CustomerShipTo", "F_SC_State", c => c.String(maxLength: 50));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CustomerShipTo", "F_SC_State");
            DropColumn("dbo.Tb_Cat_CustomerShipTo", "F_SC_City");
        }
    }
}
