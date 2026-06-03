namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PayJoyIme2 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POSCreditPayJoy", "IMEI2", c => c.String(maxLength: 250));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_POSCreditPayJoy", "IMEI2");
        }
    }
}
