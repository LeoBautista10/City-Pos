namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreFacturacionSolicitudSrcRef : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_FacturacionSolicitud", "SrcRef", c => c.String(maxLength: 50));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_FacturacionSolicitud", "SrcRef");
        }
    }
}
