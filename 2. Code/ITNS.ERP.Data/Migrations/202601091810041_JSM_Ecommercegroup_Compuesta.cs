namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Ecommercegroup_Compuesta : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Ecommerce_Cat_SubGroup", new[] { "Ecommerce_Cat_GroupId_FK" });
            DropIndex("dbo.Tb_Ecommerce_Cat_SubGroup", new[] { "Cat_CompanyId_FK", "Code" });
            CreateIndex("dbo.Tb_Ecommerce_Cat_SubGroup", new[] { "Cat_CompanyId_FK", "Ecommerce_Cat_GroupId_FK", "Code" }, unique: true);
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Ecommerce_Cat_SubGroup", new[] { "Cat_CompanyId_FK", "Ecommerce_Cat_GroupId_FK", "Code" });
            CreateIndex("dbo.Tb_Ecommerce_Cat_SubGroup", new[] { "Cat_CompanyId_FK", "Code" }, unique: true);
            CreateIndex("dbo.Tb_Ecommerce_Cat_SubGroup", "Ecommerce_Cat_GroupId_FK");
        }
    }
}
