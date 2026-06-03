namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Customer_ProspectBelongsBranchId : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Customer", "ProspectBelongsBranchId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_Customer", "ProspectBelongsBranchId_FK");
            AddForeignKey("dbo.Tb_Cat_Customer", "ProspectBelongsBranchId_FK", "dbo.Tb_WHS_Warehouse", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Customer", "ProspectBelongsBranchId_FK", "dbo.Tb_WHS_Warehouse");
            DropIndex("dbo.Tb_Cat_Customer", new[] { "ProspectBelongsBranchId_FK" });
            DropColumn("dbo.Tb_Cat_Customer", "ProspectBelongsBranchId_FK");
        }
    }
}
