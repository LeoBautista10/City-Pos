namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class validacion_Tbreason : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Cat_Reason", new[] { "Cat_CompanyId_FK", "Code" });
            CreateIndex("dbo.Tb_Cat_Reason", new[] { "Cat_CompanyId_FK", "Code", "Group" }, unique: true);
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Cat_Reason", new[] { "Cat_CompanyId_FK", "Code", "Group" });
            CreateIndex("dbo.Tb_Cat_Reason", new[] { "Cat_CompanyId_FK", "Code" }, unique: true);
        }
    }
}
