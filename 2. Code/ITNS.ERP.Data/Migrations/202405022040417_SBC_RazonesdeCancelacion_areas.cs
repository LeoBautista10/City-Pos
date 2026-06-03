namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_RazonesdeCancelacion_areas : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_RetailReasonForCancellation", "TypeOperation_CancelReason", c => c.Int(nullable: false, defaultValue:1));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_RetailReasonForCancellation", "TypeOperation_CancelReason");
        }
    }
}
