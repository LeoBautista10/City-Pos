namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_AddFkGroupVale : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_ClassificationVale", "Cat_GroupValeId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_ClassificationVale", "Cat_GroupValeId_FK");
            AddForeignKey("dbo.Tb_Cat_ClassificationVale", "Cat_GroupValeId_FK", "dbo.Tb_Cat_GroupVale", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_ClassificationVale", "Cat_GroupValeId_FK", "dbo.Tb_Cat_GroupVale");
            DropIndex("dbo.Tb_Cat_ClassificationVale", new[] { "Cat_GroupValeId_FK" });
            DropColumn("dbo.Tb_Cat_ClassificationVale", "Cat_GroupValeId_FK");
        }
    }
}
