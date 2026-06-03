namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Down_field_folio : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Sv_Folios", "Company_Id", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Sv_Folios", new[] { "Company_Id" });
            DropColumn("dbo.Tb_Sv_Folios", "Company_Id");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Sv_Folios", "Company_Id", c => c.Int());
            CreateIndex("dbo.Tb_Sv_Folios", "Company_Id");
            AddForeignKey("dbo.Tb_Sv_Folios", "Company_Id", "dbo.Tb_Cat_Company", "Id");
        }
    }
}
