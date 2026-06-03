namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_add_StartDateForCreditDays_tb_invoice : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_CFDI_Invoice", "StartDateForCreditDays", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_CFDI_Invoice", "StartDateForCreditDays");
        }
    }
}
