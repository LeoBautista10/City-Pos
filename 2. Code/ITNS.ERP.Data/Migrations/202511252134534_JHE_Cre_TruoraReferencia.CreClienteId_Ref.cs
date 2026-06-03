namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_Cre_TruoraReferenciaCreClienteId_Ref : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_TruoraReferencia", "CreClienteId_Ref", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_TruoraReferencia", "CreClienteId_Ref");
        }
    }
}
