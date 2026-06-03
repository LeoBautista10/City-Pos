namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_companyWeek : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Cat_Weekly", new[] { "Code" });
            AddColumn("dbo.Tb_Cat_Weekly", "Cat_CompanyId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cat_Weekly", new[] { "Cat_CompanyId_FK", "Code" }, unique: true);
            AddForeignKey("dbo.Tb_Cat_Weekly", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Weekly", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_Weekly", new[] { "Cat_CompanyId_FK", "Code" });
            DropColumn("dbo.Tb_Cat_Weekly", "Cat_CompanyId_FK");
            CreateIndex("dbo.Tb_Cat_Weekly", "Code", unique: true);
        }
    }
}
