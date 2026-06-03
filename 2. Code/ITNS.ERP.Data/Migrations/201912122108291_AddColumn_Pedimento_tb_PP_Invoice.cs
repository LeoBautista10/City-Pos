namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddColumn_Pedimento_tb_PP_Invoice : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.Tb_RE_Reception", name: "PedimentoId_FK", newName: "PPInvoice_PedimentoId_FK");
            RenameIndex(table: "dbo.Tb_RE_Reception", name: "IX_PedimentoId_FK", newName: "IX_PPInvoice_PedimentoId_FK");
            AddColumn("dbo.Tb_PP_Invoice", "Pedimento", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PP_Invoice", "Pedimento");
            RenameIndex(table: "dbo.Tb_RE_Reception", name: "IX_PPInvoice_PedimentoId_FK", newName: "IX_PedimentoId_FK");
            RenameColumn(table: "dbo.Tb_RE_Reception", name: "PPInvoice_PedimentoId_FK", newName: "PedimentoId_FK");
        }
    }
}
