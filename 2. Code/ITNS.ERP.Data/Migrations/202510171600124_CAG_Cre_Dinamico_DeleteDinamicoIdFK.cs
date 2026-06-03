namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_Dinamico_DeleteDinamicoIdFK : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Cre_DinamicoPonderacionCliente", "Cre_Dinamico_FK", "dbo.Tb_Cre_Dinamico");
            DropIndex("dbo.Tb_Cre_DinamicoPonderacionCliente", new[] { "Cre_Dinamico_FK" });
            DropColumn("dbo.Tb_Cre_DinamicoPonderacionCliente", "Cre_Dinamico_FK");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cre_DinamicoPonderacionCliente", "Cre_Dinamico_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cre_DinamicoPonderacionCliente", "Cre_Dinamico_FK");
            AddForeignKey("dbo.Tb_Cre_DinamicoPonderacionCliente", "Cre_Dinamico_FK", "dbo.Tb_Cre_Dinamico", "Id");
        }
    }
}
