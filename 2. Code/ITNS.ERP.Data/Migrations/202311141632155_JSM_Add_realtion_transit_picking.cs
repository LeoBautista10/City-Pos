namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_realtion_transit_picking : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Tb_PiL_PickingList", "Cat_TransitId_FK");
            AddForeignKey("dbo.Tb_PiL_PickingList", "Cat_TransitId_FK", "dbo.Tb_Sys_Transit", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PiL_PickingList", "Cat_TransitId_FK", "dbo.Tb_Sys_Transit");
            DropIndex("dbo.Tb_PiL_PickingList", new[] { "Cat_TransitId_FK" });
        }
    }
}
