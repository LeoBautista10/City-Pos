namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class txt_address : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CustomerShipTo", "Txt_Country", c => c.String(maxLength: 120));
            AddColumn("dbo.Tb_Cat_CustomerShipTo", "Txt_State", c => c.String(maxLength: 120));
            AddColumn("dbo.Tb_Cat_CustomerShipTo", "Txt_City", c => c.String(maxLength: 120));
            AddColumn("dbo.Tb_PB_PackingBox_ShipTo", "Txt_Country", c => c.String(maxLength: 120));
            AddColumn("dbo.Tb_PB_PackingBox_ShipTo", "Txt_State", c => c.String(maxLength: 120));
            AddColumn("dbo.Tb_PB_PackingBox_ShipTo", "Txt_City", c => c.String(maxLength: 120));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PB_PackingBox_ShipTo", "Txt_City");
            DropColumn("dbo.Tb_PB_PackingBox_ShipTo", "Txt_State");
            DropColumn("dbo.Tb_PB_PackingBox_ShipTo", "Txt_Country");
            DropColumn("dbo.Tb_Cat_CustomerShipTo", "Txt_City");
            DropColumn("dbo.Tb_Cat_CustomerShipTo", "Txt_State");
            DropColumn("dbo.Tb_Cat_CustomerShipTo", "Txt_Country");
        }
    }
}
