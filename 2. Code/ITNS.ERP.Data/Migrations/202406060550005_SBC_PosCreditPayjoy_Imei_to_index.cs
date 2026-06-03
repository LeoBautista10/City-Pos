namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PosCreditPayjoy_Imei_to_index : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Tb_SA_POSCreditPayJoy", "IMEI");
            CreateIndex("dbo.Tb_SA_POSCreditPayJoy", "IMEI2");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_SA_POSCreditPayJoy", new[] { "IMEI2" });
            DropIndex("dbo.Tb_SA_POSCreditPayJoy", new[] { "IMEI" });
        }
    }
}
