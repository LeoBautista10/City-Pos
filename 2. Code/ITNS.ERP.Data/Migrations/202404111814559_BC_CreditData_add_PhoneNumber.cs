namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class BC_CreditData_add_PhoneNumber : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POSCreditPayJoy", "PhoneNumber", c => c.String(maxLength: 10));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_POSCreditPayJoy", "PhoneNumber");
        }
    }
}
