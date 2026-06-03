namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_rename : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Sv_Contract_File", new[] { "Contract_SeriesiD_FK" });
            CreateIndex("dbo.Tb_Sv_Contract_File", "Contract_SeriesId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Sv_Contract_File", new[] { "Contract_SeriesId_FK" });
            CreateIndex("dbo.Tb_Sv_Contract_File", "Contract_SeriesiD_FK");
        }
    }
}
