namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Socio_Delete_FK_convenio : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Cre_Socio", "Cre_ConvenioIdFk", "dbo.Tb_Cre_Convenio");
            DropIndex("dbo.Tb_Cre_Socio", new[] { "Cre_ConvenioIdFk" });
            DropColumn("dbo.Tb_Cre_Socio", "Cre_ConvenioIdFk");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cre_Socio", "Cre_ConvenioIdFk", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cre_Socio", "Cre_ConvenioIdFk");
            AddForeignKey("dbo.Tb_Cre_Socio", "Cre_ConvenioIdFk", "dbo.Tb_Cre_Convenio", "Id");
        }
    }
}
