namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_UpdateCampo_Table_CreSTPSolicitudes : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cre_STPSolicitudes", "ClaveRastreo", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_STPSolicitudes", "ClaveRastreo", c => c.Int(nullable: false));
        }
    }
}
