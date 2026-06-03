namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_fields_receptionManifiesto_SystemAlteration_Company_PurchaseOrder : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrder", "IsManifiesto", c => c.Boolean(nullable: false,defaultValue:false));
            AddColumn("dbo.Tb_RE_ReceptionItemManifiesto", "CatArticle_ItemId_FK", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "IsManifiesto", c => c.Boolean(nullable: false, defaultValue:false));
            CreateIndex("dbo.Tb_RE_ReceptionItemManifiesto", "CatArticle_ItemId_FK");
            AddForeignKey("dbo.Tb_RE_ReceptionItemManifiesto", "CatArticle_ItemId_FK", "dbo.Tb_Cat_Article", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_RE_ReceptionItemManifiesto", "CatArticle_ItemId_FK", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_RE_ReceptionItemManifiesto", new[] { "CatArticle_ItemId_FK" });
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "IsManifiesto");
            DropColumn("dbo.Tb_RE_ReceptionItemManifiesto", "CatArticle_ItemId_FK");
            DropColumn("dbo.Tb_PO_PurchaseOrder", "IsManifiesto");
        }
    }
}
