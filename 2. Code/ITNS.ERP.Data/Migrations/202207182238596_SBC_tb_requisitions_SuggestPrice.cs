namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_tb_requisitions_SuggestPrice : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Req_RequisitionItem", "SuggestPrice", c => c.Decimal(precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Req_RequisitionItem", "SuggestPrice");
        }
    }
}
