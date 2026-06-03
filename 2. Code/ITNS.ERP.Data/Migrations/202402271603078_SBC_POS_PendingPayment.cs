namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_POS_PendingPayment : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POS", "PendingPayment", c => c.Decimal(precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_POS", "PendingPayment");
        }
    }
}
