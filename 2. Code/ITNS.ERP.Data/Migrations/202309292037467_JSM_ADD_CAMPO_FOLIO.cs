namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_ADD_CAMPO_FOLIO : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Sv_Folios", "Folio", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Sv_Folios", "Folio");
        }
    }
}
