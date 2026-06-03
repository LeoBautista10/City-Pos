namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_IdentificacionVeicular_FK_Operadores : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_IdentificacionVehicular", "TiposFiguraId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_IdentificacionVehicular", "TiposFiguraId_FK");
            AddForeignKey("dbo.Tb_Cat_IdentificacionVehicular", "TiposFiguraId_FK", "dbo.Tb_Cat_TiposFigura", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_IdentificacionVehicular", "TiposFiguraId_FK", "dbo.Tb_Cat_TiposFigura");
            DropIndex("dbo.Tb_Cat_IdentificacionVehicular", new[] { "TiposFiguraId_FK" });
            DropColumn("dbo.Tb_Cat_IdentificacionVehicular", "TiposFiguraId_FK");
        }
    }
}
