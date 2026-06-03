namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Articulo_Materialpeligroso_FK : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Article", "HazardousMaterial", c => c.Boolean(defaultValue:false));
            AddColumn("dbo.Tb_Cat_Article", "Sys_SAT_CPorte_HazardousMaterialId_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_Article", "Sys_SAT_CPorte_PackagingTypeId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_Article", "Sys_SAT_CPorte_HazardousMaterialId_FK");
            CreateIndex("dbo.Tb_Cat_Article", "Sys_SAT_CPorte_PackagingTypeId_FK");
            AddForeignKey("dbo.Tb_Cat_Article", "Sys_SAT_CPorte_HazardousMaterialId_FK", "dbo.Tb_Sys_SAT_CPorte_MaterialPeligroso", "Id");
            AddForeignKey("dbo.Tb_Cat_Article", "Sys_SAT_CPorte_PackagingTypeId_FK", "dbo.Tb_Sys_SAT_CPorte_TipoEmbalaje", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Article", "Sys_SAT_CPorte_PackagingTypeId_FK", "dbo.Tb_Sys_SAT_CPorte_TipoEmbalaje");
            DropForeignKey("dbo.Tb_Cat_Article", "Sys_SAT_CPorte_HazardousMaterialId_FK", "dbo.Tb_Sys_SAT_CPorte_MaterialPeligroso");
            DropIndex("dbo.Tb_Cat_Article", new[] { "Sys_SAT_CPorte_PackagingTypeId_FK" });
            DropIndex("dbo.Tb_Cat_Article", new[] { "Sys_SAT_CPorte_HazardousMaterialId_FK" });
            DropColumn("dbo.Tb_Cat_Article", "Sys_SAT_CPorte_PackagingTypeId_FK");
            DropColumn("dbo.Tb_Cat_Article", "Sys_SAT_CPorte_HazardousMaterialId_FK");
            DropColumn("dbo.Tb_Cat_Article", "HazardousMaterial");
        }
    }
}
