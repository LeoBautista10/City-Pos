namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class tb_buyer_code_length_10 : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Cat_Buyers", new[] { "Cat_CompanyId_FK", "Code" });
            AlterColumn("dbo.Tb_Cat_Buyers", "Code", c => c.String(nullable: false, maxLength: 10));
            CreateIndex("dbo.Tb_Cat_Buyers", new[] { "Cat_CompanyId_FK", "Code" }, unique: true);
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Cat_Buyers", new[] { "Cat_CompanyId_FK", "Code" });
            AlterColumn("dbo.Tb_Cat_Buyers", "Code", c => c.String(nullable: false, maxLength: 3));
            CreateIndex("dbo.Tb_Cat_Buyers", new[] { "Cat_CompanyId_FK", "Code" }, unique: true);
        }
    }
}
