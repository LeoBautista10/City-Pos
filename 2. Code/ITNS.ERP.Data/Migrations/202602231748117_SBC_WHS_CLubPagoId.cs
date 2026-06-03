namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_WHS_CLubPagoId : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_WHS_Warehouse", "SorianaID", c => c.String(maxLength: 10));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_WHS_Warehouse", "SorianaID");
        }
    }
}
