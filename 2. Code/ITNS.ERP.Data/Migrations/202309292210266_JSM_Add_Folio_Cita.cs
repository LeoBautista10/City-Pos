namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_Folio_Cita : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Sv_Appoiment", "Folio", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Sv_Appoiment", "Folio");
        }
    }
}
