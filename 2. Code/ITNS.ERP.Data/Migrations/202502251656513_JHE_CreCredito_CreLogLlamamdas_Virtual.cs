namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreCredito_CreLogLlamamdas_Virtual : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Cre_LogLlamadas", new[] { "Credito_Id" });
            DropColumn("dbo.Tb_Cre_LogLlamadas", "CreditoId_FK");
            RenameColumn(table: "dbo.Tb_Cre_LogLlamadas", name: "Credito_Id", newName: "CreditoId_FK");
            AlterColumn("dbo.Tb_Cre_LogLlamadas", "CreditoId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cre_LogLlamadas", "CreditoId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Cre_LogLlamadas", new[] { "CreditoId_FK" });
            AlterColumn("dbo.Tb_Cre_LogLlamadas", "CreditoId_FK", c => c.Int(nullable: false));
            RenameColumn(table: "dbo.Tb_Cre_LogLlamadas", name: "CreditoId_FK", newName: "Credito_Id");
            AddColumn("dbo.Tb_Cre_LogLlamadas", "CreditoId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cre_LogLlamadas", "Credito_Id");
        }
    }
}
