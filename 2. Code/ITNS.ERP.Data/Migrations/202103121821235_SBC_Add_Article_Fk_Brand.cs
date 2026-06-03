namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Add_Article_Fk_Brand : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Article", "Cat_BrandId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_Article", "Cat_BrandId_FK");
            AddForeignKey("dbo.Tb_Cat_Article", "Cat_BrandId_FK", "dbo.Tb_Cat_Brand", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Article", "Cat_BrandId_FK", "dbo.Tb_Cat_Brand");
            DropIndex("dbo.Tb_Cat_Article", new[] { "Cat_BrandId_FK" });
            DropColumn("dbo.Tb_Cat_Article", "Cat_BrandId_FK");
        }
    }
}
