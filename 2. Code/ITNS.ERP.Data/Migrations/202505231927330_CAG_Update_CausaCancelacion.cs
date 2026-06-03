namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Update_CausaCancelacion : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cre_VentaCancelada", "CausaCancelacion", c => c.String(maxLength: 500));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_VentaCancelada", "CausaCancelacion", c => c.String(nullable: false, maxLength: 500));
        }
    }
}
