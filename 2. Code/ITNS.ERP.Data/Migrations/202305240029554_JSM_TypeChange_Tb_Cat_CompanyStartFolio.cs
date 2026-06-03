namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_TypeChange_Tb_Cat_CompanyStartFolio : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Sv_Folios", "Company_Id", c => c.Int());
            AlterColumn("dbo.Tb_Cat_CompanyStartFolio", "Contract", c => c.Int());
            AlterColumn("dbo.Tb_Cat_CompanyStartFolio", "HelpDesk", c => c.Int());
            CreateIndex("dbo.Tb_Sv_Folios", "Company_Id");
            AddForeignKey("dbo.Tb_Sv_Folios", "Company_Id", "dbo.Tb_Cat_Company", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Sv_Folios", "Company_Id", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Sv_Folios", new[] { "Company_Id" });
            AlterColumn("dbo.Tb_Cat_CompanyStartFolio", "HelpDesk", c => c.String());
            AlterColumn("dbo.Tb_Cat_CompanyStartFolio", "Contract", c => c.String());
            DropColumn("dbo.Tb_Sv_Folios", "Company_Id");
        }
    }
}
