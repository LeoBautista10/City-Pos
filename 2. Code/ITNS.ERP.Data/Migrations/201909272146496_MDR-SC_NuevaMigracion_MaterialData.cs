namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRSC_NuevaMigracion_MaterialData : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", new[] { "Cat_RQ_AdhesiveBaseId_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", new[] { "Cat_RQ_AdhesiveTypeId_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", new[] { "Cat_RQ_TypeSupportId_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", new[] { "Cat_RQ_AdhesiveAreaId_FK" });
            AlterColumn("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_AdhesiveBaseId_FK", c => c.Int());
            AlterColumn("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_AdhesiveTypeId_FK", c => c.Int());
            AlterColumn("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_TypeSupportId_FK", c => c.Int());
            AlterColumn("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_AdhesiveAreaId_FK", c => c.Int());
            CreateIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_AdhesiveBaseId_FK");
            CreateIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_AdhesiveTypeId_FK");
            CreateIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_TypeSupportId_FK");
            CreateIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_AdhesiveAreaId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", new[] { "Cat_RQ_AdhesiveAreaId_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", new[] { "Cat_RQ_TypeSupportId_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", new[] { "Cat_RQ_AdhesiveTypeId_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", new[] { "Cat_RQ_AdhesiveBaseId_FK" });
            AlterColumn("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_AdhesiveAreaId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_TypeSupportId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_AdhesiveTypeId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_AdhesiveBaseId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_AdhesiveAreaId_FK");
            CreateIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_TypeSupportId_FK");
            CreateIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_AdhesiveTypeId_FK");
            CreateIndex("dbo.Tb_RQ_RequestQuotation_MaterialData", "Cat_RQ_AdhesiveBaseId_FK");
        }
    }
}
