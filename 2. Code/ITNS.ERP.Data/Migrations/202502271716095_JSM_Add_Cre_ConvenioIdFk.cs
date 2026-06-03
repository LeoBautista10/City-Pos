namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_Cre_ConvenioIdFk : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Socio", "Cre_ConvenioIdFk", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cre_Socio", "Cre_ConvenioIdFk");
            AddForeignKey("dbo.Tb_Cre_Socio", "Cre_ConvenioIdFk", "dbo.Tb_Cre_Convenio", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_Socio", "Cre_ConvenioIdFk", "dbo.Tb_Cre_Convenio");
            DropIndex("dbo.Tb_Cre_Socio", new[] { "Cre_ConvenioIdFk" });
            DropColumn("dbo.Tb_Cre_Socio", "Cre_ConvenioIdFk");
        }
    }
}
