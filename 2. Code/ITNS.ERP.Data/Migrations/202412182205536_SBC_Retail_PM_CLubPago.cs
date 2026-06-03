namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Retail_PM_CLubPago : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_RetailPaymentMethod", "ItsClubPago", c => c.Boolean(nullable: false,defaultValue:false));
            AddColumn("dbo.Tb_SA_POSPaymentsMethod", "ItsClubPago", c => c.Boolean(nullable: false,defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_POSPaymentsMethod", "ItsClubPago");
            DropColumn("dbo.Tb_Cat_RetailPaymentMethod", "ItsClubPago");
        }
    }
}
