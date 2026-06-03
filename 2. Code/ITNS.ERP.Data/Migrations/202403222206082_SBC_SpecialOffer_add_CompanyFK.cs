namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_SpecialOffer_add_CompanyFK : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_SpecialOffer", "Cat_CompanyId_FK", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Cat_SpecialOffer", "Company_Id", c => c.Int());
            CreateIndex("dbo.Tb_Cat_SpecialOffer", "Company_Id");
            AddForeignKey("dbo.Tb_Cat_SpecialOffer", "Company_Id", "dbo.Tb_Cat_Company", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_SpecialOffer", "Company_Id", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_SpecialOffer", new[] { "Company_Id" });
            DropColumn("dbo.Tb_Cat_SpecialOffer", "Company_Id");
            DropColumn("dbo.Tb_Cat_SpecialOffer", "Cat_CompanyId_FK");
        }
    }
}
