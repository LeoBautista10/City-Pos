namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_tb_requisition_item_add_Cat_CostCenterId_FK : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Req_RequisitionItem", "Cat_CostCenterId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Req_RequisitionItem", "Cat_CostCenterId_FK");
            AddForeignKey("dbo.Tb_Req_RequisitionItem", "Cat_CostCenterId_FK", "dbo.Tb_Cat_CostCenter", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Req_RequisitionItem", "Cat_CostCenterId_FK", "dbo.Tb_Cat_CostCenter");
            DropIndex("dbo.Tb_Req_RequisitionItem", new[] { "Cat_CostCenterId_FK" });
            DropColumn("dbo.Tb_Req_RequisitionItem", "Cat_CostCenterId_FK");
        }
    }
}
