namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Ajuste_promos : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Cat_Group_SpecialOffer", new[] { "Cat_CompanyId_FK" });
            AlterColumn("dbo.Tb_Cat_Group_SpecialOffer", "Code", c => c.String(nullable: false, maxLength: 10));
            AlterColumn("dbo.Tb_Cat_Group_SpecialOffer", "Name", c => c.String(nullable: false, maxLength: 120));
            AlterColumn("dbo.Tb_Cat_Group_SpecialOffer", "Description", c => c.String(maxLength: 300));
            CreateIndex("dbo.Tb_Cat_Group_SpecialOffer", new[] { "Cat_CompanyId_FK", "Code" }, unique: true);
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Cat_Group_SpecialOffer", new[] { "Cat_CompanyId_FK", "Code" });
            AlterColumn("dbo.Tb_Cat_Group_SpecialOffer", "Description", c => c.String());
            AlterColumn("dbo.Tb_Cat_Group_SpecialOffer", "Name", c => c.String());
            AlterColumn("dbo.Tb_Cat_Group_SpecialOffer", "Code", c => c.String());
            CreateIndex("dbo.Tb_Cat_Group_SpecialOffer", "Cat_CompanyId_FK");
        }
    }
}
