namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Add_SAlesfiles_FK_pikingList : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_SaleFiles", "PickingListId_FK", c => c.Int());
            CreateIndex("dbo.Tb_SA_SaleFiles", "PickingListId_FK");
            AddForeignKey("dbo.Tb_SA_SaleFiles", "PickingListId_FK", "dbo.Tb_PiL_PickingList", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_SaleFiles", "PickingListId_FK", "dbo.Tb_PiL_PickingList");
            DropIndex("dbo.Tb_SA_SaleFiles", new[] { "PickingListId_FK" });
            DropColumn("dbo.Tb_SA_SaleFiles", "PickingListId_FK");
        }
    }
}
