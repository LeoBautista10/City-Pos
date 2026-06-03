namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_AjusteTablasMovimientosConvenios : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Cre_MovimientosCapitalConvenio", "Cre_InversionistaId_FK", "dbo.Tb_Cre_Inversionista");
            DropIndex("dbo.Tb_Cre_MovimientosCapitalConvenio", new[] { "Cre_InversionistaId_FK" });
            AddColumn("dbo.Tb_Cre_MovimientosCapitalInversionista", "Cre_InversionistaId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cre_MovimientosCapitalInversionista", "Cre_InversionistaId_FK");
            AddForeignKey("dbo.Tb_Cre_MovimientosCapitalInversionista", "Cre_InversionistaId_FK", "dbo.Tb_Cre_Inversionista", "Id");
            DropColumn("dbo.Tb_Cre_MovimientosCapitalConvenio", "Cre_InversionistaId_FK");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cre_MovimientosCapitalConvenio", "Cre_InversionistaId_FK", c => c.Int(nullable: false));
            DropForeignKey("dbo.Tb_Cre_MovimientosCapitalInversionista", "Cre_InversionistaId_FK", "dbo.Tb_Cre_Inversionista");
            DropIndex("dbo.Tb_Cre_MovimientosCapitalInversionista", new[] { "Cre_InversionistaId_FK" });
            DropColumn("dbo.Tb_Cre_MovimientosCapitalInversionista", "Cre_InversionistaId_FK");
            CreateIndex("dbo.Tb_Cre_MovimientosCapitalConvenio", "Cre_InversionistaId_FK");
            AddForeignKey("dbo.Tb_Cre_MovimientosCapitalConvenio", "Cre_InversionistaId_FK", "dbo.Tb_Cre_Inversionista", "Id");
        }
    }
}
