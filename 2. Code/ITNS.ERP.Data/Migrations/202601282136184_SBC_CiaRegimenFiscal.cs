namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_CiaRegimenFiscal : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Company", "SAT_TaxRegimeId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_Company", "SAT_TaxRegimeId_FK");
            AddForeignKey("dbo.Tb_Cat_Company", "SAT_TaxRegimeId_FK", "dbo.Tb_Sys_SAT_TaxRegime", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Company", "SAT_TaxRegimeId_FK", "dbo.Tb_Sys_SAT_TaxRegime");
            DropIndex("dbo.Tb_Cat_Company", new[] { "SAT_TaxRegimeId_FK" });
            DropColumn("dbo.Tb_Cat_Company", "SAT_TaxRegimeId_FK");
        }
    }
}
