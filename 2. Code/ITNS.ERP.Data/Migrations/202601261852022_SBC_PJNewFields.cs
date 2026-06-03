namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PJNewFields : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POSCreditPayJoy", "OrdinaryFixedAnnualRate", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_SA_POSCreditPayJoy", "CreaditAmount", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_SA_POSCreditPayJoy", "TotalAmaountToPay", c => c.Decimal(precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_POSCreditPayJoy", "TotalAmaountToPay");
            DropColumn("dbo.Tb_SA_POSCreditPayJoy", "CreaditAmount");
            DropColumn("dbo.Tb_SA_POSCreditPayJoy", "OrdinaryFixedAnnualRate");
        }
    }
}
