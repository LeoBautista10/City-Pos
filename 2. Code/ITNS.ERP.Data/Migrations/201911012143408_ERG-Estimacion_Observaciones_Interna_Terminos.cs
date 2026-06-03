namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERGEstimacion_Observaciones_Interna_Terminos : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PiL_PickingList", "ProjectSale_InternalObservations", c => c.String(maxLength: 1000));
            AddColumn("dbo.Tb_PiL_PickingList", "ProjectSale_Terms", c => c.String(maxLength: 1000));
            DropColumn("dbo.Tb_PiL_PickingList", "ProjectSale_Observations");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_PiL_PickingList", "ProjectSale_Observations", c => c.String(maxLength: 1000));
            DropColumn("dbo.Tb_PiL_PickingList", "ProjectSale_Terms");
            DropColumn("dbo.Tb_PiL_PickingList", "ProjectSale_InternalObservations");
        }
    }
}
