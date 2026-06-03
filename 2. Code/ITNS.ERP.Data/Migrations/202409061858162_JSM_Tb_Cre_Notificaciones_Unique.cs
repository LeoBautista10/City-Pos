namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Tb_Cre_Notificaciones_Unique : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Cre_Notificaciones", new[] { "Cat_CompanyId_FK" });
            CreateIndex("dbo.Tb_Cre_Notificaciones", new[] { "Cat_CompanyId_FK", "DiasVencidos" }, unique: true);
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Cre_Notificaciones", new[] { "Cat_CompanyId_FK", "DiasVencidos" });
            CreateIndex("dbo.Tb_Cre_Notificaciones", "Cat_CompanyId_FK");
        }
    }
}
