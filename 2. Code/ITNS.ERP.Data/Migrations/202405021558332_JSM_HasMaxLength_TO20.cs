namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_HasMaxLength_TO20 : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Cat_Brand", new[] { "Cat_CompanyId_FK", "Name", "Code" });
            AlterColumn("dbo.Tb_Cat_Brand", "Code", c => c.String(nullable: false, maxLength: 20));
            CreateIndex("dbo.Tb_Cat_Brand", new[] { "Cat_CompanyId_FK", "Name", "Code" }, unique: true);
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Cat_Brand", new[] { "Cat_CompanyId_FK", "Name", "Code" });
            AlterColumn("dbo.Tb_Cat_Brand", "Code", c => c.String(nullable: false, maxLength: 10));
            CreateIndex("dbo.Tb_Cat_Brand", new[] { "Cat_CompanyId_FK", "Name", "Code" }, unique: true);
        }
    }
}
