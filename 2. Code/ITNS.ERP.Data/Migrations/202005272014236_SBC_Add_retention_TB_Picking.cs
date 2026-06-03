namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Add_retention_TB_Picking : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PiL_PickingList", "Cat_ValueTaxesId_FK", c => c.Int());
            AddColumn("dbo.Tb_PiL_PickingList", "RetentionRate", c => c.Decimal(precision: 18, scale: 4));
            AddColumn("dbo.Tb_PiL_PickingList", "RetentionAmount", c => c.Decimal(precision: 18, scale: 6));
            CreateIndex("dbo.Tb_PiL_PickingList", "Cat_ValueTaxesId_FK");
            AddForeignKey("dbo.Tb_PiL_PickingList", "Cat_ValueTaxesId_FK", "dbo.Tb_Cat_ValueTaxes", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PiL_PickingList", "Cat_ValueTaxesId_FK", "dbo.Tb_Cat_ValueTaxes");
            DropIndex("dbo.Tb_PiL_PickingList", new[] { "Cat_ValueTaxesId_FK" });
            DropColumn("dbo.Tb_PiL_PickingList", "RetentionAmount");
            DropColumn("dbo.Tb_PiL_PickingList", "RetentionRate");
            DropColumn("dbo.Tb_PiL_PickingList", "Cat_ValueTaxesId_FK");
        }
    }
}
