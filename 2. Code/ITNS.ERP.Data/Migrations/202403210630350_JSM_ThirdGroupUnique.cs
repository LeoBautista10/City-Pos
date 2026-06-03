namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_ThirdGroupUnique : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Cat_ThirdGroup", new[] { "Cat_SubGroupId_FK" });
            DropIndex("dbo.Tb_Cat_ThirdGroup", new[] { "Cat_CompanyId_FK", "Code" });
            CreateIndex("dbo.Tb_Cat_ThirdGroup", new[] { "Cat_SubGroupId_FK", "Code" }, unique: true);
            CreateIndex("dbo.Tb_Cat_ThirdGroup", "Cat_CompanyId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Cat_ThirdGroup", new[] { "Cat_CompanyId_FK" });
            DropIndex("dbo.Tb_Cat_ThirdGroup", new[] { "Cat_SubGroupId_FK", "Code" });
            CreateIndex("dbo.Tb_Cat_ThirdGroup", new[] { "Cat_CompanyId_FK", "Code" }, unique: true);
            CreateIndex("dbo.Tb_Cat_ThirdGroup", "Cat_SubGroupId_FK");
        }
    }
}
