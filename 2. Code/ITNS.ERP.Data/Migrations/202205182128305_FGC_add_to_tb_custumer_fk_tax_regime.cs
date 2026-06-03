namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FGC_add_to_tb_custumer_fk_tax_regime : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Customer", "SAT_TaxRegime_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_Customer", "SAT_TaxRegime_FK");
            AddForeignKey("dbo.Tb_Cat_Customer", "SAT_TaxRegime_FK", "dbo.Tb_Sys_SAT_TaxRegime", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Customer", "SAT_TaxRegime_FK", "dbo.Tb_Sys_SAT_TaxRegime");
            DropIndex("dbo.Tb_Cat_Customer", new[] { "SAT_TaxRegime_FK" });
            DropColumn("dbo.Tb_Cat_Customer", "SAT_TaxRegime_FK");
        }
    }
}
