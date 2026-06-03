namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_CirculoCredito_UpdateFolioConsultaOtorgante : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cre_CirculoCredito", "FolioConsultaOtorgante", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_CirculoCredito", "FolioConsultaOtorgante", c => c.Int(nullable: false));
        }
    }
}
