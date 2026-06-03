namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_OXXO_AddCampo : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_OXXOPayReferencias", "Activa", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_OXXOPayReferencias", "Activa");
        }
    }
}
