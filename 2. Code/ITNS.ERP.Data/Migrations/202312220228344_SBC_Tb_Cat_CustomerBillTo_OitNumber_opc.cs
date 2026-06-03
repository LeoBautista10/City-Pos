namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Tb_Cat_CustomerBillTo_OitNumber_opc : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cat_CustomerBillTo", "OutdoorNumber", c => c.String(maxLength: 10));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cat_CustomerBillTo", "OutdoorNumber", c => c.String(nullable: false, maxLength: 10));
        }
    }
}
