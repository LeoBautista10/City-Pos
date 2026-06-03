namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProviderTaxRegimen : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Provider", "SAT_TaxRegime_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_Provider", "SAT_TaxRegime_Id", c => c.Int());
            CreateIndex("dbo.Tb_Cat_Provider", "SAT_TaxRegime_Id");
            AddForeignKey("dbo.Tb_Cat_Provider", "SAT_TaxRegime_Id", "dbo.Tb_Sys_SAT_TaxRegime", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Provider", "SAT_TaxRegime_Id", "dbo.Tb_Sys_SAT_TaxRegime");
            DropIndex("dbo.Tb_Cat_Provider", new[] { "SAT_TaxRegime_Id" });
            DropColumn("dbo.Tb_Cat_Provider", "SAT_TaxRegime_Id");
            DropColumn("dbo.Tb_Cat_Provider", "SAT_TaxRegime_FK");
        }
    }
}
