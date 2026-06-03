namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERGProduccion_PedidoProyecta : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Pln_PlanningHead", "Pil_PickingListId_FK", c => c.Int());
            AddColumn("dbo.Tb_Pln_PlanningHead", "Close", c => c.Boolean(nullable: false));
            CreateIndex("dbo.Tb_Pln_PlanningHead", "Pil_PickingListId_FK");
            AddForeignKey("dbo.Tb_Pln_PlanningHead", "Pil_PickingListId_FK", "dbo.Tb_PiL_PickingList", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Pln_PlanningHead", "Pil_PickingListId_FK", "dbo.Tb_PiL_PickingList");
            DropIndex("dbo.Tb_Pln_PlanningHead", new[] { "Pil_PickingListId_FK" });
            DropColumn("dbo.Tb_Pln_PlanningHead", "Close");
            DropColumn("dbo.Tb_Pln_PlanningHead", "Pil_PickingListId_FK");
        }
    }
}
