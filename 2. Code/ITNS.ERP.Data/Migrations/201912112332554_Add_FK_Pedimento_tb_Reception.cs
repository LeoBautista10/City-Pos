namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_FK_Pedimento_tb_Reception : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_RE_Reception", "PedimentoId_FK", c => c.Int());
            CreateIndex("dbo.Tb_RE_Reception", "PedimentoId_FK");
            AddForeignKey("dbo.Tb_RE_Reception", "PedimentoId_FK", "dbo.Tb_PP_Invoice", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_RE_Reception", "PedimentoId_FK", "dbo.Tb_PP_Invoice");
            DropIndex("dbo.Tb_RE_Reception", new[] { "PedimentoId_FK" });
            DropColumn("dbo.Tb_RE_Reception", "PedimentoId_FK");
        }
    }
}
