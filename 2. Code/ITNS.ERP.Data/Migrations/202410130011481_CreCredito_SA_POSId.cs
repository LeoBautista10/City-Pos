namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreCredito_SA_POSId : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Credito", "SA_POSId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cre_Credito", "SA_POSId_FK");
            AddForeignKey("dbo.Tb_Cre_Credito", "SA_POSId_FK", "dbo.Tb_SA_POS", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_Credito", "SA_POSId_FK", "dbo.Tb_SA_POS");
            DropIndex("dbo.Tb_Cre_Credito", new[] { "SA_POSId_FK" });
            DropColumn("dbo.Tb_Cre_Credito", "SA_POSId_FK");
        }
    }
}
