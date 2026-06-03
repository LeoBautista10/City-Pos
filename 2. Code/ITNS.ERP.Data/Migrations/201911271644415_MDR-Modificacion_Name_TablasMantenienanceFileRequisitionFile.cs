namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRModificacion_Name_TablasMantenienanceFileRequisitionFile : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Req_RequisitionFile", "Name", c => c.String(maxLength: 60));
            AlterColumn("dbo.Tb_MA_MaintenanceFile", "Name", c => c.String(maxLength: 60));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_MA_MaintenanceFile", "Name", c => c.String(nullable: false, maxLength: 60));
            AlterColumn("dbo.Tb_Req_RequisitionFile", "Name", c => c.String(nullable: false, maxLength: 60));
        }
    }
}
