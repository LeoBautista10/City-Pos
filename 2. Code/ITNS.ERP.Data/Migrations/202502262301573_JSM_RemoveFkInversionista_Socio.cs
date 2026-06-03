namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_RemoveFkInversionista_Socio : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Cre_Socio", "Cre_InversionistaId_Fk", "dbo.Tb_Cre_Inversionista");
            DropIndex("dbo.Tb_Cre_Socio", new[] { "Cre_InversionistaId_Fk" });
            DropColumn("dbo.Tb_Cre_Socio", "Cre_InversionistaId_Fk");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cre_Socio", "Cre_InversionistaId_Fk", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cre_Socio", "Cre_InversionistaId_Fk");
            AddForeignKey("dbo.Tb_Cre_Socio", "Cre_InversionistaId_Fk", "dbo.Tb_Cre_Inversionista", "Id");
        }
    }
}
